using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using org.mariuszgromada.math.mxparser.mathcollection;
using org.mariuszgromada.math.mxparser.parsertokens;
using org.mariuszgromada.math.mxparser.syntaxchecker;

namespace org.mariuszgromada.math.mxparser;

[CLSCompliant(true)]
public class Expression
{
	internal const int NOT_FOUND = -1;

	internal const int FOUND = 0;

	internal const bool INTERNAL = true;

	private const bool WITH_EXP_STR = true;

	private const bool NO_EXP_STR = false;

	public const bool NO_SYNTAX_ERRORS = true;

	public const bool SYNTAX_ERROR_OR_STATUS_UNKNOWN = false;

	internal string expressionString;

	private string description;

	internal List<Argument> argumentsList;

	internal List<Function> functionsList;

	internal List<Constant> constantsList;

	private List<KeyWord> keyWordsList;

	private List<org.mariuszgromada.math.mxparser.parsertokens.Token> initialTokens;

	private List<org.mariuszgromada.math.mxparser.parsertokens.Token> tokensList;

	internal List<Expression> relatedExpressionsList;

	private double computingTime;

	private bool expressionWasModified;

	internal bool recursiveMode;

	private bool verboseMode;

	internal bool disableUlpRounding;

	internal const bool DISABLE_ULP_ROUNDING = true;

	internal const bool KEEP_ULP_ROUNDING_SETTINGS = false;

	private bool syntaxStatus;

	private string errorMessage;

	private bool recursionCallPending;

	private int recursionCallsCounter;

	private bool parserKeyWordsOnly;

	internal bool UDFExpression;

	internal List<double> UDFVariadicParamsAtRunTime;

	private bool internalClone;

	private int optionsChangesetNumber = -1;

	private const string FUNCTION = "function";

	private const string ARGUMENT = "argument";

	private const string UNITCONST = "unit/const";

	private const string ERROR = "error";

	internal void addRelatedExpression(Expression expression)
	{
		if (expression != null && expression != this && !relatedExpressionsList.Contains(expression))
		{
			relatedExpressionsList.Add(expression);
		}
	}

	internal void removeRelatedExpression(Expression expression)
	{
		relatedExpressionsList.Remove(expression);
	}

	internal void showRelatedExpressions()
	{
		mXparser.consolePrintln();
		mXparser.consolePrintln(description + " = " + expressionString + ":");
		foreach (Expression relatedExpressions in relatedExpressionsList)
		{
			mXparser.consolePrintln("-> " + relatedExpressions.description + " = " + relatedExpressions.expressionString);
		}
	}

	public string getErrorMessage()
	{
		return errorMessage;
	}

	public bool getSyntaxStatus()
	{
		return syntaxStatus;
	}

	internal void setSyntaxStatus(bool syntaxStatus, string errorMessage)
	{
		this.syntaxStatus = syntaxStatus;
		this.errorMessage = errorMessage;
		expressionWasModified = false;
	}

	internal void setExpressionModifiedFlag()
	{
		if (recursionCallPending)
		{
			return;
		}
		recursionCallPending = true;
		recursionCallsCounter = 0;
		internalClone = false;
		expressionWasModified = true;
		syntaxStatus = false;
		errorMessage = "Syntax status unknown.";
		foreach (Expression relatedExpressions in relatedExpressionsList)
		{
			relatedExpressions.setExpressionModifiedFlag();
		}
		recursionCallPending = false;
	}

	private void expressionInternalVarsInit()
	{
		description = "";
		errorMessage = "";
		computingTime = 0.0;
		recursionCallPending = false;
		recursionCallsCounter = 0;
		internalClone = false;
		parserKeyWordsOnly = false;
		disableUlpRounding = false;
	}

	private void expressionInit()
	{
		argumentsList = new List<Argument>();
		functionsList = new List<Function>();
		constantsList = new List<Constant>();
		relatedExpressionsList = new List<Expression>();
		setSilentMode();
		disableRecursiveMode();
		expressionInternalVarsInit();
	}

	public Expression(params PrimitiveElement[] elements)
	{
		expressionString = "";
		expressionInit();
		setExpressionModifiedFlag();
		addDefinitions(elements);
	}

	public Expression(string expressionString, params PrimitiveElement[] elements)
	{
		expressionInit();
		this.expressionString = expressionString ?? "";
		setExpressionModifiedFlag();
		addDefinitions(elements);
	}

	internal Expression(string expressionString, bool parserKeyWordsOnly)
	{
		expressionInit();
		this.expressionString = expressionString ?? "";
		setExpressionModifiedFlag();
		this.parserKeyWordsOnly = parserKeyWordsOnly;
	}

	internal Expression(string expressionString, List<org.mariuszgromada.math.mxparser.parsertokens.Token> initialTokens, List<Argument> argumentsList, List<Function> functionsList, List<Constant> constantsList, bool disableUlpRounding, bool UDFExpression, List<double> UDFVariadicParamsAtRunTime)
	{
		this.expressionString = expressionString ?? "";
		this.initialTokens = initialTokens;
		this.argumentsList = argumentsList;
		this.functionsList = functionsList;
		this.constantsList = constantsList;
		relatedExpressionsList = new List<Expression>();
		expressionWasModified = false;
		syntaxStatus = true;
		description = "_internal_";
		errorMessage = "";
		computingTime = 0.0;
		recursionCallPending = false;
		recursionCallsCounter = 0;
		internalClone = false;
		parserKeyWordsOnly = false;
		this.UDFExpression = UDFExpression;
		this.UDFVariadicParamsAtRunTime = UDFVariadicParamsAtRunTime;
		this.disableUlpRounding = disableUlpRounding;
		setSilentMode();
		disableRecursiveMode();
	}

	internal Expression(string expressionString, List<Argument> argumentsList, List<Function> functionsList, List<Constant> constantsList, bool i, bool UDFExpression, List<double> UDFVariadicParamsAtRunTime)
	{
		this.expressionString = expressionString ?? "";
		expressionInternalVarsInit();
		setSilentMode();
		disableRecursiveMode();
		this.argumentsList = argumentsList;
		this.functionsList = functionsList;
		this.constantsList = constantsList;
		this.UDFExpression = UDFExpression;
		this.UDFVariadicParamsAtRunTime = UDFVariadicParamsAtRunTime;
		relatedExpressionsList = new List<Expression>();
		setExpressionModifiedFlag();
	}

	private Expression(Expression expression)
	{
		expressionString = expression.expressionString ?? "";
		description = expression.description ?? "";
		argumentsList = expression.argumentsList;
		functionsList = expression.functionsList;
		constantsList = expression.constantsList;
		keyWordsList = expression.keyWordsList;
		relatedExpressionsList = expression.relatedExpressionsList;
		computingTime = 0.0;
		expressionWasModified = expression.expressionWasModified;
		recursiveMode = expression.recursiveMode;
		verboseMode = expression.verboseMode;
		syntaxStatus = expression.syntaxStatus;
		errorMessage = expression.errorMessage ?? "";
		recursionCallPending = expression.recursionCallPending;
		parserKeyWordsOnly = expression.parserKeyWordsOnly;
		disableUlpRounding = expression.disableUlpRounding;
		UDFExpression = expression.UDFExpression;
		UDFVariadicParamsAtRunTime = expression.UDFVariadicParamsAtRunTime;
		internalClone = true;
	}

	public void setExpressionString(string expressionString)
	{
		this.expressionString = expressionString;
		setExpressionModifiedFlag();
	}

	public string getExpressionString()
	{
		return expressionString;
	}

	public void clearExpressionString()
	{
		expressionString = "";
		setExpressionModifiedFlag();
	}

	public void setDescription(string description)
	{
		this.description = description;
	}

	public string getDescription()
	{
		return description;
	}

	public void clearDescription()
	{
		description = "";
	}

	public void setVerboseMode()
	{
		verboseMode = true;
	}

	public void setSilentMode()
	{
		verboseMode = false;
	}

	public bool getVerboseMode()
	{
		return verboseMode;
	}

	internal void setRecursiveMode()
	{
		recursiveMode = true;
	}

	internal void disableRecursiveMode()
	{
		recursiveMode = false;
	}

	public bool getRecursiveMode()
	{
		return recursiveMode;
	}

	public double getComputingTime()
	{
		return computingTime;
	}

	public void addDefinitions(params PrimitiveElement[] elements)
	{
		foreach (PrimitiveElement primitiveElement in elements)
		{
			int myTypeId = primitiveElement.getMyTypeId();
			if (primitiveElement != null)
			{
				switch (myTypeId)
				{
				case 101:
					addArguments((Argument)primitiveElement);
					break;
				case 104:
					addConstants((Constant)primitiveElement);
					break;
				case 103:
					addFunctions((Function)primitiveElement);
					break;
				case 102:
					addArguments((Argument)primitiveElement);
					break;
				}
			}
		}
	}

	public void removeDefinitions(params PrimitiveElement[] elements)
	{
		foreach (PrimitiveElement primitiveElement in elements)
		{
			int myTypeId = primitiveElement.getMyTypeId();
			if (primitiveElement != null)
			{
				switch (myTypeId)
				{
				case 101:
					removeArguments((Argument)primitiveElement);
					break;
				case 104:
					removeConstants((Constant)primitiveElement);
					break;
				case 103:
					removeFunctions((Function)primitiveElement);
					break;
				case 102:
					removeArguments((Argument)primitiveElement);
					break;
				}
			}
		}
	}

	public void addArguments(params Argument[] arguments)
	{
		foreach (Argument argument in arguments)
		{
			if (argument != null)
			{
				argumentsList.Add(argument);
				argument.addRelatedExpression(this);
			}
		}
		setExpressionModifiedFlag();
	}

	public void defineArguments(params string[] argumentsNames)
	{
		for (int i = 0; i < argumentsNames.Length; i++)
		{
			Argument argument = new Argument(argumentsNames[i]);
			argument.addRelatedExpression(this);
			argumentsList.Add(argument);
		}
		setExpressionModifiedFlag();
	}

	public void defineArgument(string argumentName, double argumentValue)
	{
		Argument argument = new Argument(argumentName, argumentValue);
		argument.addRelatedExpression(this);
		argumentsList.Add(argument);
		setExpressionModifiedFlag();
	}

	public int getArgumentIndex(string argumentName)
	{
		int count = argumentsList.Count;
		if (count > 0)
		{
			int num = 0;
			int num2 = -1;
			while (num < count && num2 == -1)
			{
				if (argumentsList[num].getArgumentName().Equals(argumentName))
				{
					num2 = 0;
				}
				else
				{
					num++;
				}
			}
			if (num2 == 0)
			{
				return num;
			}
			return -1;
		}
		return -1;
	}

	public Argument getArgument(string argumentName)
	{
		int argumentIndex = getArgumentIndex(argumentName);
		if (argumentIndex == -1)
		{
			return null;
		}
		return argumentsList[argumentIndex];
	}

	public Argument getArgument(int argumentIndex)
	{
		if (argumentIndex < 0 || argumentIndex >= argumentsList.Count)
		{
			return null;
		}
		return argumentsList[argumentIndex];
	}

	public int getArgumentsNumber()
	{
		return argumentsList.Count;
	}

	public void setArgumentValue(string argumentName, double argumentValue)
	{
		int argumentIndex = getArgumentIndex(argumentName);
		if (argumentIndex != -1)
		{
			argumentsList[argumentIndex].setArgumentValue(argumentValue);
		}
	}

	public double getArgumentValue(string argumentName)
	{
		int argumentIndex = getArgumentIndex(argumentName);
		if (argumentIndex != -1)
		{
			return argumentsList[argumentIndex].getArgumentValue();
		}
		return double.NaN;
	}

	public void removeArguments(params string[] argumentsNames)
	{
		foreach (string argumentName in argumentsNames)
		{
			int argumentIndex = getArgumentIndex(argumentName);
			if (argumentIndex != -1)
			{
				argumentsList[argumentIndex].removeRelatedExpression(this);
				argumentsList.RemoveAt(argumentIndex);
			}
		}
		setExpressionModifiedFlag();
	}

	public void removeArguments(params Argument[] arguments)
	{
		foreach (Argument argument in arguments)
		{
			if (argument != null)
			{
				argumentsList.Remove(argument);
				argument.removeRelatedExpression(this);
			}
		}
		setExpressionModifiedFlag();
	}

	public void removeAllArguments()
	{
		foreach (Argument arguments in argumentsList)
		{
			arguments.removeRelatedExpression(this);
		}
		argumentsList.Clear();
		setExpressionModifiedFlag();
	}

	public void addConstants(params Constant[] constants)
	{
		foreach (Constant constant in constants)
		{
			if (constant != null)
			{
				constantsList.Add(constant);
				constant.addRelatedExpression(this);
			}
		}
		setExpressionModifiedFlag();
	}

	public void defineConstant(string constantName, double constantValue)
	{
		Constant constant = new Constant(constantName, constantValue);
		constant.addRelatedExpression(this);
		constantsList.Add(constant);
		setExpressionModifiedFlag();
	}

	public int getConstantIndex(string constantName)
	{
		int count = constantsList.Count;
		if (count > 0)
		{
			int num = 0;
			int num2 = -1;
			while (num < count && num2 == -1)
			{
				if (constantsList[num].getConstantName().Equals(constantName))
				{
					num2 = 0;
				}
				else
				{
					num++;
				}
			}
			if (num2 == 0)
			{
				return num;
			}
			return -1;
		}
		return -1;
	}

	public Constant getConstant(string constantName)
	{
		int constantIndex = getConstantIndex(constantName);
		if (constantIndex == -1)
		{
			return null;
		}
		return constantsList[constantIndex];
	}

	public Constant getConstant(int constantIndex)
	{
		if (constantIndex < 0 || constantIndex >= constantsList.Count)
		{
			return null;
		}
		return constantsList[constantIndex];
	}

	public int getConstantsNumber()
	{
		return constantsList.Count;
	}

	public void removeConstants(params string[] constantsNames)
	{
		foreach (string constantName in constantsNames)
		{
			int constantIndex = getConstantIndex(constantName);
			if (constantIndex != -1)
			{
				constantsList[constantIndex].removeRelatedExpression(this);
				constantsList.RemoveAt(constantIndex);
			}
		}
		setExpressionModifiedFlag();
	}

	public void removeConstants(params Constant[] constants)
	{
		foreach (Constant constant in constants)
		{
			if (constant != null)
			{
				constantsList.Remove(constant);
				constant.removeRelatedExpression(this);
				setExpressionModifiedFlag();
			}
		}
	}

	public void removeAllConstants()
	{
		foreach (Constant constants in constantsList)
		{
			constants.removeRelatedExpression(this);
		}
		constantsList.Clear();
		setExpressionModifiedFlag();
	}

	public void addFunctions(params Function[] functions)
	{
		foreach (Function function in functions)
		{
			if (function != null)
			{
				functionsList.Add(function);
				if (function.getFunctionBodyType() == 1)
				{
					function.addRelatedExpression(this);
				}
			}
		}
		setExpressionModifiedFlag();
	}

	public void defineFunction(string functionName, string functionExpressionString, params string[] argumentsNames)
	{
		Function function = new Function(functionName, functionExpressionString, argumentsNames);
		functionsList.Add(function);
		function.addRelatedExpression(this);
		setExpressionModifiedFlag();
	}

	public int getFunctionIndex(string functionName)
	{
		int count = functionsList.Count;
		if (count > 0)
		{
			int num = 0;
			int num2 = -1;
			while (num < count && num2 == -1)
			{
				if (functionsList[num].getFunctionName().Equals(functionName))
				{
					num2 = 0;
				}
				else
				{
					num++;
				}
			}
			if (num2 == 0)
			{
				return num;
			}
			return -1;
		}
		return -1;
	}

	public Function getFunction(string functionName)
	{
		int functionIndex = getFunctionIndex(functionName);
		if (functionIndex == -1)
		{
			return null;
		}
		return functionsList[functionIndex];
	}

	public Function getFunction(int functionIndex)
	{
		if (functionIndex < 0 || functionIndex >= functionsList.Count)
		{
			return null;
		}
		return functionsList[functionIndex];
	}

	public int getFunctionsNumber()
	{
		return functionsList.Count;
	}

	public void removeFunctions(params string[] functionsNames)
	{
		foreach (string functionName in functionsNames)
		{
			int functionIndex = getFunctionIndex(functionName);
			if (functionIndex != -1)
			{
				Function function = functionsList[functionIndex];
				function.removeRelatedExpression(this);
				functionsList.Remove(function);
			}
		}
		setExpressionModifiedFlag();
	}

	public void removeFunctions(params Function[] functions)
	{
		foreach (Function function in functions)
		{
			if (function != null)
			{
				function.removeRelatedExpression(this);
				functionsList.Remove(function);
			}
		}
		setExpressionModifiedFlag();
	}

	public void removeAllFunctions()
	{
		foreach (Function functions in functionsList)
		{
			functions.removeRelatedExpression(this);
		}
		functionsList.Clear();
		setExpressionModifiedFlag();
	}

	private void setToNumber(int pos, double number, bool ulpRound)
	{
		org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[pos];
		if (mXparser.ulpRounding && !disableUlpRounding)
		{
			if (ulpRound)
			{
				if (double.IsNaN(number) || double.IsInfinity(number))
				{
					token.tokenValue = number;
				}
				else
				{
					int num = MathFunctions.ulpDecimalDigitsBefore(number);
					if (num >= 0)
					{
						token.tokenValue = MathFunctions.round(number, num);
					}
					else
					{
						token.tokenValue = number;
					}
				}
			}
			else
			{
				token.tokenValue = number;
			}
		}
		else
		{
			token.tokenValue = number;
		}
		token.tokenTypeId = 0;
		token.tokenId = 1;
		token.keyWord = "_num_";
	}

	private void setToNumber(int pos, double number)
	{
		setToNumber(pos, number, ulpRound: false);
	}

	private void f1SetDecreaseRemove(int pos, double result, bool ulpRound)
	{
		setToNumber(pos, result, ulpRound);
		tokensList[pos].tokenLevel--;
		tokensList.RemoveAt(pos + 1);
	}

	private void f1SetDecreaseRemove(int pos, double result)
	{
		f1SetDecreaseRemove(pos, result, ulpRound: false);
	}

	private void f2SetDecreaseRemove(int pos, double result, bool ulpRound)
	{
		setToNumber(pos, result, ulpRound);
		tokensList[pos].tokenLevel--;
		tokensList.RemoveAt(pos + 2);
		tokensList.RemoveAt(pos + 1);
	}

	private void f2SetDecreaseRemove(int pos, double result)
	{
		f2SetDecreaseRemove(pos, result, ulpRound: false);
	}

	private void f3SetDecreaseRemove(int pos, double result, bool ulpRound)
	{
		setToNumber(pos, result, ulpRound);
		tokensList[pos].tokenLevel--;
		tokensList.RemoveAt(pos + 3);
		tokensList.RemoveAt(pos + 2);
		tokensList.RemoveAt(pos + 1);
	}

	private void f3SetDecreaseRemove(int pos, double result)
	{
		f3SetDecreaseRemove(pos, result, ulpRound: false);
	}

	private void opSetDecreaseRemove(int pos, double result, bool ulpRound)
	{
		setToNumber(pos, result, ulpRound);
		tokensList.RemoveAt(pos + 1);
		tokensList.RemoveAt(pos - 1);
	}

	private void opSetDecreaseRemove(int pos, double result)
	{
		opSetDecreaseRemove(pos, result, ulpRound: false);
	}

	private void calcSetDecreaseRemove(int pos, double result, bool ulpRound)
	{
		setToNumber(pos, result, ulpRound);
		tokensList[pos].tokenLevel--;
		int num = pos + 1;
		int i;
		for (i = num + 1; tokensList[i].tokenTypeId != 20 || tokensList[i].tokenId != 2 || tokensList[i].tokenLevel != tokensList[num].tokenLevel; i++)
		{
		}
		for (int num2 = i; num2 >= num; num2--)
		{
			tokensList.RemoveAt(num2);
		}
	}

	private void calcSetDecreaseRemove(int pos, double result)
	{
		calcSetDecreaseRemove(pos, result, ulpRound: false);
	}

	private void variadicSetDecreaseRemove(int pos, double value, int length, bool ulpRound)
	{
		setToNumber(pos, value, ulpRound);
		tokensList[pos].tokenLevel--;
		for (int num = pos + length; num > pos; num--)
		{
			tokensList.RemoveAt(num);
		}
	}

	private void variadicSetDecreaseRemove(int pos, double value, int length)
	{
		variadicSetDecreaseRemove(pos, value, length, ulpRound: false);
	}

	private void ifSetRemove(int pos, double ifCondition, bool ulpRound)
	{
		int num = pos + 1;
		int tokenLevel = tokensList[num].tokenLevel;
		int i;
		for (i = num + 1; tokensList[i].tokenTypeId != 20 || tokensList[i].tokenId != 3 || tokensList[i].tokenLevel != tokenLevel; i++)
		{
		}
		int j;
		for (j = i + 1; tokensList[j].tokenTypeId != 20 || tokensList[j].tokenId != 3 || tokensList[j].tokenLevel != tokenLevel; j++)
		{
		}
		int k;
		for (k = j + 1; tokensList[k].tokenTypeId != 20 || tokensList[k].tokenId != 2 || tokensList[k].tokenLevel != tokenLevel; k++)
		{
		}
		if (!double.IsNaN(ifCondition))
		{
			if (ifCondition != 0.0)
			{
				setToNumber(j + 1, double.NaN);
				tokensList[j + 1].tokenLevel = tokenLevel;
				removeTokens(j + 2, k - 1);
			}
			else
			{
				setToNumber(i + 1, double.NaN);
				tokensList[i + 1].tokenLevel = tokenLevel;
				removeTokens(i + 2, j - 1);
			}
		}
		else
		{
			setToNumber(i + 1, double.NaN);
			setToNumber(j + 1, double.NaN);
			tokensList[i + 1].tokenLevel = tokenLevel;
			tokensList[j + 1].tokenLevel = tokenLevel;
			removeTokens(j + 2, k - 1);
			removeTokens(i + 2, j - 1);
		}
		setToNumber(num + 1, ifCondition, ulpRound);
		tokensList[num + 1].tokenLevel = tokenLevel;
		removeTokens(num + 2, i - 1);
		tokensList[pos].tokenId = 2;
	}

	private void removeTokens(int from, int to)
	{
		if (from < to)
		{
			for (int num = to; num >= from; num--)
			{
				tokensList.RemoveAt(num);
			}
		}
		else if (from == to)
		{
			tokensList.RemoveAt(from);
		}
	}

	private void ifSetRemove(int pos, double ifCondition)
	{
		ifSetRemove(pos, ifCondition, ulpRound: false);
	}

	private List<org.mariuszgromada.math.mxparser.parsertokens.Token> createInitialTokens(int startPos, int endPos, List<org.mariuszgromada.math.mxparser.parsertokens.Token> tokensList)
	{
		List<org.mariuszgromada.math.mxparser.parsertokens.Token> list = new List<org.mariuszgromada.math.mxparser.parsertokens.Token>();
		for (int i = startPos; i <= endPos; i++)
		{
			org.mariuszgromada.math.mxparser.parsertokens.Token item = tokensList[i].clone();
			list.Add(item);
		}
		return list;
	}

	private int getParametersNumber(int pos)
	{
		int num = pos + 1;
		if (num == initialTokens.Count)
		{
			return -1;
		}
		if (initialTokens[num].tokenTypeId == 20 && initialTokens[num].tokenId == 1)
		{
			int tokenLevel = initialTokens[num].tokenLevel;
			int i;
			for (i = num + 1; initialTokens[i].tokenTypeId != 20 || initialTokens[i].tokenId != 2 || initialTokens[i].tokenLevel != tokenLevel; i++)
			{
			}
			if (i == num + 1)
			{
				return 0;
			}
			int num2 = 0;
			for (int j = num; j < i; j++)
			{
				org.mariuszgromada.math.mxparser.parsertokens.Token token = initialTokens[j];
				if (token.tokenTypeId == 20 && token.tokenId == 3 && token.tokenLevel == tokenLevel)
				{
					num2++;
				}
			}
			return num2 + 1;
		}
		return -1;
	}

	private List<FunctionParameter> getFunctionParameters(int pos, List<org.mariuszgromada.math.mxparser.parsertokens.Token> tokensList)
	{
		List<FunctionParameter> list = new List<FunctionParameter>();
		int num = pos + 2;
		int tokenLevel = tokensList[pos + 1].tokenLevel;
		int fromIndex = num;
		bool flag = false;
		List<org.mariuszgromada.math.mxparser.parsertokens.Token> list2 = new List<org.mariuszgromada.math.mxparser.parsertokens.Token>();
		string text = "";
		do
		{
			org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[num];
			bool flag2 = false;
			bool flag3 = false;
			if (token.tokenLevel == tokenLevel && token.tokenTypeId == 20)
			{
				if (token.tokenId == 2)
				{
					flag3 = true;
				}
				else if (token.tokenId == 3)
				{
					flag2 = true;
				}
			}
			if (flag3 || flag2)
			{
				if (num > pos + 2)
				{
					list.Add(new FunctionParameter(list2, text, fromIndex, num - 1));
					list2 = new List<org.mariuszgromada.math.mxparser.parsertokens.Token>();
					text = "";
					fromIndex = num + 1;
				}
			}
			else
			{
				list2.Add(token);
				text += token.tokenStr;
			}
			if (flag3)
			{
				flag = true;
			}
			else
			{
				num++;
			}
		}
		while (!flag);
		return list;
	}

	private ArgumentParameter getParamArgument(string argumentName)
	{
		ArgumentParameter argumentParameter = new ArgumentParameter();
		argumentParameter.index = getArgumentIndex(argumentName);
		argumentParameter.argument = getArgument(argumentParameter.index);
		argumentParameter.presence = 0;
		if (argumentParameter.argument == null)
		{
			argumentParameter.argument = new Argument(argumentName);
			argumentsList.Add(argumentParameter.argument);
			argumentParameter.index = argumentsList.Count - 1;
			argumentParameter.presence = -1;
		}
		else
		{
			argumentParameter.initialValue = argumentParameter.argument.argumentValue;
			argumentParameter.initialType = argumentParameter.argument.argumentType;
			argumentParameter.argument.argumentValue = argumentParameter.argument.getArgumentValue();
			argumentParameter.argument.argumentType = 1;
		}
		return argumentParameter;
	}

	private void clearParamArgument(ArgumentParameter argParam)
	{
		if (argParam.presence == -1)
		{
			argumentsList.RemoveAt(argParam.index);
			return;
		}
		argParam.argument.argumentValue = argParam.initialValue;
		argParam.argument.argumentType = argParam.initialType;
	}

	private void FREE_ARGUMENT(int pos)
	{
		Argument argument = argumentsList[tokensList[pos].tokenId];
		bool flag = argument.getVerboseMode();
		if (verboseMode)
		{
			argument.setVerboseMode();
		}
		setToNumber(pos, argument.getArgumentValue());
		if (!flag)
		{
			argument.setSilentMode();
		}
	}

	private void DEPENDENT_ARGUMENT(int pos)
	{
		Argument argument = argumentsList[tokensList[pos].tokenId];
		bool flag = argument.getVerboseMode();
		if (verboseMode)
		{
			argument.setVerboseMode();
		}
		int count = tokensList.Count;
		org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[pos];
		double argumentValue = argument.getArgumentValue();
		int count2 = tokensList.Count;
		if (count == count2)
		{
			org.mariuszgromada.math.mxparser.parsertokens.Token token2 = tokensList[pos];
			if (token.tokenTypeId == token2.tokenTypeId && token.tokenId == token2.tokenId)
			{
				setToNumber(pos, argumentValue);
			}
		}
		if (!flag)
		{
			argument.setSilentMode();
		}
	}

	private void USER_FUNCTION(int pos)
	{
		Function function = functionsList[tokensList[pos].tokenId];
		Function function2;
		if (function.getRecursiveMode())
		{
			function2 = function.clone();
			function2.functionExpression.recursionCallsCounter = recursionCallsCounter;
		}
		else
		{
			function2 = function;
		}
		function2.functionExpression.UDFVariadicParamsAtRunTime = getNumbers(pos);
		int parametersNumber = function2.getParametersNumber();
		if (!function2.isVariadic)
		{
			for (int i = 0; i < parametersNumber; i++)
			{
				function2.setArgumentValue(i, tokensList[pos + i + 1].tokenValue);
			}
		}
		bool flag = function2.getVerboseMode();
		if (verboseMode)
		{
			function2.setVerboseMode();
		}
		int count = tokensList.Count;
		org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[pos];
		double number;
		try
		{
			number = function2.calculate();
		}
		catch (Exception ex)
		{
			number = double.NaN;
			errorMessage = ex.Message;
		}
		int count2 = tokensList.Count;
		if (count == count2)
		{
			org.mariuszgromada.math.mxparser.parsertokens.Token token2 = tokensList[pos];
			if (token.tokenTypeId == token2.tokenTypeId && token.tokenId == token2.tokenId)
			{
				setToNumber(pos, number);
				tokensList[pos].tokenLevel--;
				for (int num = parametersNumber; num > 0; num--)
				{
					tokensList.RemoveAt(pos + num);
				}
			}
		}
		if (!flag)
		{
			function2.setSilentMode();
		}
	}

	private void USER_CONSTANT(int pos)
	{
		Constant constant = constantsList[tokensList[pos].tokenId];
		setToNumber(pos, constant.getConstantValue());
	}

	private void RECURSIVE_ARGUMENT(int pos)
	{
		double tokenValue = tokensList[pos + 1].tokenValue;
		RecursiveArgument recursiveArgument = (RecursiveArgument)argumentsList[tokensList[pos].tokenId];
		bool flag = recursiveArgument.getVerboseMode();
		if (verboseMode)
		{
			recursiveArgument.setVerboseMode();
		}
		double argumentValue = recursiveArgument.getArgumentValue(tokenValue);
		f1SetDecreaseRemove(pos, argumentValue);
		if (!flag)
		{
			recursiveArgument.setSilentMode();
		}
	}

	private void CONSTANT(int pos)
	{
		double number = double.NaN;
		switch (tokensList[pos].tokenId)
		{
		case 1:
			number = Math.PI;
			break;
		case 2:
			number = Math.E;
			break;
		case 3:
			number = 0.5772156649015329;
			break;
		case 4:
			number = 1.618033988749895;
			break;
		case 5:
			number = 1.324717957244746;
			break;
		case 6:
			number = 0.70258;
			break;
		case 7:
			number = 4.66920160910299;
			break;
		case 8:
			number = 2.5029078750958926;
			break;
		case 9:
			number = 0.6601618158468696;
			break;
		case 10:
			number = 0.26149721284764277;
			break;
		case 11:
			number = 1.9021605823;
			break;
		case 12:
			number = 0.87058838;
			break;
		case 13:
			number = -2.7E-09;
			break;
		case 14:
			number = 0.915965594177219;
			break;
		case 15:
			number = 0.7642236535892206;
			break;
		case 16:
			number = 1.13198824;
			break;
		case 17:
			number = 1.0;
			break;
		case 18:
			number = 1.451369234883381;
			break;
		case 19:
			number = 1.6066951524152917;
			break;
		case 20:
			number = 0.2801694990238691;
			break;
		case 21:
			number = 0.30366300289873266;
			break;
		case 22:
			number = 0.353236371854996;
			break;
		case 23:
			number = 0.6243299885435508;
			break;
		case 24:
			number = 0.6434105463;
			break;
		case 25:
			number = 0.6627434193491816;
			break;
		case 26:
			number = 0.8093940205;
			break;
		case 27:
			number = 1.0986858055;
			break;
		case 28:
			number = 3.2758229187218113;
			break;
		case 29:
			number = 1.2020569031595942;
			break;
		case 30:
			number = 1.3063778838630806;
			break;
		case 31:
			number = 1.4560749485826896;
			break;
		case 32:
			number = 1.4670780794;
			break;
		case 33:
			number = 1.5396007178;
			break;
		case 34:
			number = 1.7052111401053678;
			break;
		case 35:
			number = 2.5849817595792532;
			break;
		case 36:
			number = 2.6854520010653062;
			break;
		case 37:
			number = 2.8077702420285195;
			break;
		case 38:
			number = 0.5;
			break;
		case 39:
			number = 2.295587149392638;
			break;
		case 40:
			number = 0.5671432904097838;
			break;
		case 41:
			number = 0.187859;
			break;
		case 42:
			number = 1.045163780117493;
			break;
		case 43:
			number = 0.5963473623231941;
			break;
		case 101:
			number = 299792458.0;
			break;
		case 102:
			number = 6.67408E-11;
			break;
		case 103:
			number = 9.80665;
			break;
		case 104:
			number = 6.62607004E-34;
			break;
		case 105:
			number = 1.0545718001391127E-34;
			break;
		case 106:
			number = 1.616229E-35;
			break;
		case 107:
			number = 2.17647E-08;
			break;
		case 108:
			number = 5.39116E-44;
			break;
		case 201:
			number = 9460730472580800.0;
			break;
		case 202:
			number = 149597870700.0;
			break;
		case 203:
			number = 30856775814913620.0;
			break;
		case 204:
			number = 3.085677581491362E+19;
			break;
		case 205:
			number = 6378137.0;
			break;
		case 206:
			number = 6356752.3;
			break;
		case 207:
			number = 6371008.8;
			break;
		case 208:
			number = 5.9722E+24;
			break;
		case 209:
			number = 149598022990.6324;
			break;
		case 210:
			number = 1737100.0;
			break;
		case 211:
			number = 7.34582809714E+22;
			break;
		case 212:
			number = 384399000.0;
			break;
		case 213:
			number = 695700000.0;
			break;
		case 214:
			number = 1.98842039204614E+30;
			break;
		case 215:
			number = 2439700.0;
			break;
		case 216:
			number = 3.3026266E+23;
			break;
		case 217:
			number = 57909036552.2286;
			break;
		case 218:
			number = 6051800.0;
			break;
		case 219:
			number = 4.867343E+24;
			break;
		case 220:
			number = 108208927009.1724;
			break;
		case 221:
			number = 3389500.0;
			break;
		case 222:
			number = 6.390254E+23;
			break;
		case 223:
			number = 227939134030.3053;
			break;
		case 224:
			number = 69911000.0;
			break;
		case 225:
			number = 1.8979651600000002E+27;
			break;
		case 226:
			number = 778297882103.8201;
			break;
		case 227:
			number = 58232000.0;
			break;
		case 228:
			number = 5.6830857980000005E+26;
			break;
		case 229:
			number = 1429392694751.43;
			break;
		case 230:
			number = 25362000.0;
			break;
		case 231:
			number = 8.681189920000001E+25;
			break;
		case 232:
			number = 2875031718260.88;
			break;
		case 233:
			number = 24622000.0;
			break;
		case 234:
			number = 1.024053134E+26;
			break;
		case 235:
			number = 4504449781152.961;
			break;
		case 301:
			number = 1.0;
			break;
		case 302:
			number = 0.0;
			break;
		case 999:
			number = double.NaN;
			break;
		case 303:
			number = UDFVariadicParamsAtRunTime.Count;
			break;
		}
		setToNumber(pos, number);
	}

	private void UNIT(int pos)
	{
		double number = double.NaN;
		switch (tokensList[pos].tokenId)
		{
		case 1:
			number = 0.01;
			break;
		case 2:
			number = 0.001;
			break;
		case 101:
			number = 1E+24;
			break;
		case 102:
			number = 1E+21;
			break;
		case 103:
			number = 1E+18;
			break;
		case 104:
			number = 1000000000000000.0;
			break;
		case 105:
			number = 1000000000000.0;
			break;
		case 106:
			number = 1000000000.0;
			break;
		case 107:
			number = 1000000.0;
			break;
		case 108:
			number = 1000.0;
			break;
		case 109:
			number = 100.0;
			break;
		case 110:
			number = 10.0;
			break;
		case 111:
			number = 0.1;
			break;
		case 112:
			number = 0.01;
			break;
		case 113:
			number = 0.001;
			break;
		case 114:
			number = 1E-06;
			break;
		case 115:
			number = 1E-09;
			break;
		case 116:
			number = 1E-12;
			break;
		case 117:
			number = 1E-15;
			break;
		case 118:
			number = 1E-18;
			break;
		case 119:
			number = 1E-21;
			break;
		case 120:
			number = 1E-24;
			break;
		case 201:
			number = 1.0;
			break;
		case 202:
			number = 1000.0;
			break;
		case 203:
			number = 0.01;
			break;
		case 204:
			number = 0.001;
			break;
		case 205:
			number = 0.025400000000000002;
			break;
		case 206:
			number = 0.9144;
			break;
		case 207:
			number = 0.3048;
			break;
		case 208:
			number = 1609.344;
			break;
		case 209:
			number = 1852.0;
			break;
		case 301:
			number = 1.0;
			break;
		case 302:
			number = 0.0001;
			break;
		case 303:
			number = 1E-06;
			break;
		case 304:
			number = 100.0;
			break;
		case 305:
			number = 10000.0;
			break;
		case 306:
			number = 4046.8564224000006;
			break;
		case 307:
			number = 1000000.0;
			break;
		case 401:
			number = 1E-09;
			break;
		case 402:
			number = 1.0000000000000002E-06;
			break;
		case 403:
			number = 1.0;
			break;
		case 404:
			number = 1000000000.0;
			break;
		case 405:
			number = 1.0000000000000002E-06;
			break;
		case 406:
			number = 0.0010000000000000002;
			break;
		case 407:
			number = 0.003785411780000001;
			break;
		case 408:
			number = 0.00047317647300000007;
			break;
		case 501:
			number = 1.0;
			break;
		case 502:
			number = 0.001;
			break;
		case 503:
			number = 60.0;
			break;
		case 504:
			number = 3600.0;
			break;
		case 505:
			number = 86400.0;
			break;
		case 506:
			number = 604800.0;
			break;
		case 507:
			number = 31557600.0;
			break;
		case 508:
			number = 1.0;
			break;
		case 509:
			number = 0.001;
			break;
		case 510:
			number = 1E-06;
			break;
		case 511:
			number = 0.01;
			break;
		case 512:
			number = 1000.0;
			break;
		case 513:
			number = 0.0283495231;
			break;
		case 514:
			number = 0.45359237;
			break;
		case 601:
			number = 1.0;
			break;
		case 602:
			number = 1024.0;
			break;
		case 603:
			number = 1048576.0;
			break;
		case 604:
			number = 1073741824.0;
			break;
		case 605:
			number = 1099511627776.0;
			break;
		case 606:
			number = 1125899906842624.0;
			break;
		case 607:
			number = 1.152921504606847E+18;
			break;
		case 608:
			number = 1.1805916207174113E+21;
			break;
		case 609:
			number = 1.2089258196146292E+24;
			break;
		case 610:
			number = 8.0;
			break;
		case 611:
			number = 8192.0;
			break;
		case 612:
			number = 8388608.0;
			break;
		case 613:
			number = 8589934592.0;
			break;
		case 614:
			number = 8796093022208.0;
			break;
		case 615:
			number = 9007199254740992.0;
			break;
		case 616:
			number = 9.223372036854776E+18;
			break;
		case 617:
			number = 9.44473296573929E+21;
			break;
		case 618:
			number = 9.671406556917033E+24;
			break;
		case 701:
			number = 1.0;
			break;
		case 702:
			number = 1.6021766208E-19;
			break;
		case 703:
			number = 1.6021766208000002E-16;
			break;
		case 704:
			number = 1.6021766208000001E-13;
			break;
		case 705:
			number = 1.6021766208000002E-10;
			break;
		case 706:
			number = 1.6021766208000002E-07;
			break;
		case 801:
			number = 1.0;
			break;
		case 802:
			number = 5.0 / 18.0;
			break;
		case 803:
			number = 0.44704;
			break;
		case 804:
			number = 0.514444444;
			break;
		case 901:
			number = 1.0;
			break;
		case 902:
			number = 7.716049382716049E-05;
			break;
		case 903:
			number = 0.00012417777777777778;
			break;
		case 1001:
			number = 1.0;
			break;
		case 1002:
			number = Math.PI / 180.0;
			break;
		case 1003:
			number = 0.0002908882086657216;
			break;
		case 1004:
			number = 4.84813681109536E-06;
			break;
		}
		setToNumber(pos, number);
	}

	private void RANDOM_VARIABLE(int pos)
	{
		double number = double.NaN;
		switch (tokensList[pos].tokenId)
		{
		case 1:
			number = ProbabilityDistributions.rndUniformContinuous(ProbabilityDistributions.randomGenerator);
			break;
		case 2:
			number = ProbabilityDistributions.rndInteger(ProbabilityDistributions.randomGenerator);
			break;
		case 3:
			number = ProbabilityDistributions.rndInteger(-10, 10, ProbabilityDistributions.randomGenerator);
			break;
		case 4:
			number = ProbabilityDistributions.rndInteger(-100, 100, ProbabilityDistributions.randomGenerator);
			break;
		case 5:
			number = ProbabilityDistributions.rndInteger(-1000, 1000, ProbabilityDistributions.randomGenerator);
			break;
		case 6:
			number = ProbabilityDistributions.rndInteger(-10000, 10000, ProbabilityDistributions.randomGenerator);
			break;
		case 7:
			number = ProbabilityDistributions.rndInteger(-100000, 100000, ProbabilityDistributions.randomGenerator);
			break;
		case 8:
			number = ProbabilityDistributions.rndInteger(-1000000, 1000000, ProbabilityDistributions.randomGenerator);
			break;
		case 9:
			number = ProbabilityDistributions.rndInteger(-10000000, 10000000, ProbabilityDistributions.randomGenerator);
			break;
		case 10:
			number = ProbabilityDistributions.rndInteger(-100000000, 100000000, ProbabilityDistributions.randomGenerator);
			break;
		case 11:
			number = ProbabilityDistributions.rndInteger(-1000000000, 1000000000, ProbabilityDistributions.randomGenerator);
			break;
		case 12:
			number = ProbabilityDistributions.rndInteger(0, 2147483646, ProbabilityDistributions.randomGenerator);
			break;
		case 13:
			number = ProbabilityDistributions.rndInteger(0, 10, ProbabilityDistributions.randomGenerator);
			break;
		case 14:
			number = ProbabilityDistributions.rndInteger(0, 100, ProbabilityDistributions.randomGenerator);
			break;
		case 15:
			number = ProbabilityDistributions.rndInteger(0, 1000, ProbabilityDistributions.randomGenerator);
			break;
		case 16:
			number = ProbabilityDistributions.rndInteger(0, 10000, ProbabilityDistributions.randomGenerator);
			break;
		case 17:
			number = ProbabilityDistributions.rndInteger(0, 100000, ProbabilityDistributions.randomGenerator);
			break;
		case 18:
			number = ProbabilityDistributions.rndInteger(0, 1000000, ProbabilityDistributions.randomGenerator);
			break;
		case 19:
			number = ProbabilityDistributions.rndInteger(0, 10000000, ProbabilityDistributions.randomGenerator);
			break;
		case 20:
			number = ProbabilityDistributions.rndInteger(0, 100000000, ProbabilityDistributions.randomGenerator);
			break;
		case 21:
			number = ProbabilityDistributions.rndInteger(0, 1000000000, ProbabilityDistributions.randomGenerator);
			break;
		case 22:
			number = ProbabilityDistributions.rndInteger(1, 2147483646, ProbabilityDistributions.randomGenerator);
			break;
		case 23:
			number = ProbabilityDistributions.rndInteger(1, 10, ProbabilityDistributions.randomGenerator);
			break;
		case 24:
			number = ProbabilityDistributions.rndInteger(1, 100, ProbabilityDistributions.randomGenerator);
			break;
		case 25:
			number = ProbabilityDistributions.rndInteger(1, 1000, ProbabilityDistributions.randomGenerator);
			break;
		case 26:
			number = ProbabilityDistributions.rndInteger(1, 10000, ProbabilityDistributions.randomGenerator);
			break;
		case 27:
			number = ProbabilityDistributions.rndInteger(1, 100000, ProbabilityDistributions.randomGenerator);
			break;
		case 28:
			number = ProbabilityDistributions.rndInteger(1, 1000000, ProbabilityDistributions.randomGenerator);
			break;
		case 29:
			number = ProbabilityDistributions.rndInteger(1, 10000000, ProbabilityDistributions.randomGenerator);
			break;
		case 30:
			number = ProbabilityDistributions.rndInteger(1, 100000000, ProbabilityDistributions.randomGenerator);
			break;
		case 31:
			number = ProbabilityDistributions.rndInteger(1, 1000000000, ProbabilityDistributions.randomGenerator);
			break;
		case 32:
			number = ProbabilityDistributions.rndNormal(0.0, 1.0, ProbabilityDistributions.randomGenerator);
			break;
		}
		setToNumber(pos, number);
	}

	private double getTokenValue(int tokenIndex)
	{
		return tokensList[tokenIndex].tokenValue;
	}

	private void TETRATION(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, MathFunctions.tetration(tokenValue, tokenValue2), ulpRound: true);
	}

	private void POWER(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, MathFunctions.power(tokenValue, tokenValue2), ulpRound: true);
	}

	private void MODULO(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, MathFunctions.mod(tokenValue, tokenValue2));
	}

	private void DIVIDE(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, MathFunctions.div(tokenValue, tokenValue2), ulpRound: true);
	}

	private void MULTIPLY(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, tokenValue * tokenValue2, ulpRound: true);
	}

	private void PLUS(int pos)
	{
		org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[pos + 1];
		if (pos > 0)
		{
			org.mariuszgromada.math.mxparser.parsertokens.Token token2 = tokensList[pos - 1];
			if (token2.tokenTypeId == 0 && token.tokenTypeId == 0)
			{
				opSetDecreaseRemove(pos, token2.tokenValue + token.tokenValue, ulpRound: true);
			}
			else if (token.tokenTypeId == 0)
			{
				setToNumber(pos, token.tokenValue);
				tokensList.RemoveAt(pos + 1);
			}
		}
		else if (token.tokenTypeId == 0)
		{
			setToNumber(pos, token.tokenValue);
			tokensList.RemoveAt(pos + 1);
		}
	}

	private void MINUS(int pos)
	{
		org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[pos + 1];
		if (pos > 0)
		{
			org.mariuszgromada.math.mxparser.parsertokens.Token token2 = tokensList[pos - 1];
			if (token2.tokenTypeId == 0 && token.tokenTypeId == 0)
			{
				opSetDecreaseRemove(pos, token2.tokenValue - token.tokenValue, ulpRound: true);
			}
			else if (token.tokenTypeId == 0)
			{
				setToNumber(pos, 0.0 - token.tokenValue);
				tokensList.RemoveAt(pos + 1);
			}
		}
		else if (token.tokenTypeId == 0)
		{
			setToNumber(pos, 0.0 - token.tokenValue);
			tokensList.RemoveAt(pos + 1);
		}
	}

	private void AND(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BooleanAlgebra.and(tokenValue, tokenValue2));
	}

	private void OR(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BooleanAlgebra.or(tokenValue, tokenValue2));
	}

	private void NAND(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BooleanAlgebra.nand(tokenValue, tokenValue2));
	}

	private void NOR(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BooleanAlgebra.nor(tokenValue, tokenValue2));
	}

	private void XOR(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BooleanAlgebra.xor(tokenValue, tokenValue2));
	}

	private void IMP(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BooleanAlgebra.imp(tokenValue, tokenValue2));
	}

	private void CIMP(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BooleanAlgebra.cimp(tokenValue, tokenValue2));
	}

	private void NIMP(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BooleanAlgebra.nimp(tokenValue, tokenValue2));
	}

	private void CNIMP(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BooleanAlgebra.cnimp(tokenValue, tokenValue2));
	}

	private void EQV(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BooleanAlgebra.eqv(tokenValue, tokenValue2));
	}

	private void NEG(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		setToNumber(pos, BooleanAlgebra.not(tokenValue));
		tokensList.RemoveAt(pos + 1);
	}

	private void EQ(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BinaryRelations.eq(tokenValue, tokenValue2));
	}

	private void NEQ(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BinaryRelations.neq(tokenValue, tokenValue2));
	}

	private void LT(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BinaryRelations.lt(tokenValue, tokenValue2));
	}

	private void GT(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BinaryRelations.gt(tokenValue, tokenValue2));
	}

	private void LEQ(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BinaryRelations.leq(tokenValue, tokenValue2));
	}

	private void GEQ(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		double tokenValue2 = getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, BinaryRelations.geq(tokenValue, tokenValue2));
	}

	private void BITWISE_COMPL(int pos)
	{
		long num = (long)getTokenValue(pos + 1);
		setToNumber(pos, ~num);
		tokensList.RemoveAt(pos + 1);
	}

	private void BITWISE_AND(int pos)
	{
		long num = (long)getTokenValue(pos - 1);
		long num2 = (long)getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, num & num2);
	}

	private void BITWISE_OR(int pos)
	{
		long num = (long)getTokenValue(pos - 1);
		long num2 = (long)getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, num | num2);
	}

	private void BITWISE_XOR(int pos)
	{
		long num = (long)getTokenValue(pos - 1);
		long num2 = (long)getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, num ^ num2);
	}

	private void BITWISE_LEFT_SHIFT(int pos)
	{
		long num = (long)getTokenValue(pos - 1);
		int num2 = (int)getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, num << num2);
	}

	private void BITWISE_RIGHT_SHIFT(int pos)
	{
		long num = (long)getTokenValue(pos - 1);
		int num2 = (int)getTokenValue(pos + 1);
		opSetDecreaseRemove(pos, num >> num2);
	}

	private void SIN(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.sin(tokenValue));
	}

	private void COS(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.cos(tokenValue));
	}

	private void TAN(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.tan(tokenValue));
	}

	private void CTAN(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.ctan(tokenValue));
	}

	private void SEC(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.sec(tokenValue));
	}

	private void COSEC(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.cosec(tokenValue));
	}

	private void ASIN(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.asin(tokenValue));
	}

	private void ACOS(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.acos(tokenValue));
	}

	private void ATAN(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.atan(tokenValue));
	}

	private void ACTAN(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.actan(tokenValue));
	}

	private void LN(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.ln(tokenValue));
	}

	private void LOG2(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.log2(tokenValue));
	}

	private void LOG10(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.log10(tokenValue));
	}

	private void RAD(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.rad(tokenValue));
	}

	private void EXP(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.exp(tokenValue));
	}

	private void SQRT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.sqrt(tokenValue));
	}

	private void SINH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.sinh(tokenValue));
	}

	private void COSH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.cosh(tokenValue));
	}

	private void TANH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.tanh(tokenValue));
	}

	private void COTH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.coth(tokenValue));
	}

	private void SECH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.sech(tokenValue));
	}

	private void CSCH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.csch(tokenValue));
	}

	private void DEG(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.deg(tokenValue));
	}

	private void ABS(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.abs(tokenValue));
	}

	private void SGN(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.sgn(tokenValue));
	}

	private void FLOOR(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.floor(tokenValue));
	}

	private void CEIL(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.ceil(tokenValue));
	}

	private void ARSINH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.arsinh(tokenValue));
	}

	private void ARCOSH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.arcosh(tokenValue));
	}

	private void ARTANH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.artanh(tokenValue));
	}

	private void ARCOTH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.arcoth(tokenValue));
	}

	private void ARSECH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.arsech(tokenValue));
	}

	private void ARCSCH(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.arcsch(tokenValue));
	}

	private void SA(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.sa(tokenValue));
	}

	private void SINC(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.sinc(tokenValue));
	}

	private void BELL_NUMBER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.bellNumber(tokenValue));
	}

	private void LUCAS_NUMBER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.lucasNumber(tokenValue));
	}

	private void FIBONACCI_NUMBER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.fibonacciNumber(tokenValue));
	}

	private void HARMONIC_NUMBER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.harmonicNumber(tokenValue));
	}

	private void IS_PRIME(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, NumberTheory.primeTest(tokenValue));
	}

	private void PRIME_COUNT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, NumberTheory.primeCount(tokenValue));
	}

	private void EXP_INT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.exponentialIntegralEi(tokenValue));
	}

	private void LOG_INT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.logarithmicIntegralLi(tokenValue));
	}

	private void OFF_LOG_INT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.offsetLogarithmicIntegralLi(tokenValue));
	}

	private void FACT(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		setToNumber(pos, MathFunctions.factorial(tokenValue));
		tokensList.RemoveAt(pos - 1);
	}

	private void PERC(int pos)
	{
		double tokenValue = getTokenValue(pos - 1);
		setToNumber(pos, tokenValue * 0.01);
		tokensList.RemoveAt(pos - 1);
	}

	private void NOT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, BooleanAlgebra.not(tokenValue));
	}

	private void GAUSS_ERF(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.erf(tokenValue));
	}

	private void GAUSS_ERFC(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.erfc(tokenValue));
	}

	private void GAUSS_ERF_INV(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.erfInv(tokenValue));
	}

	private void GAUSS_ERFC_INV(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.erfcInv(tokenValue));
	}

	private void ULP(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.ulp(tokenValue));
	}

	private void ISNAN(int pos)
	{
		if (double.IsNaN(getTokenValue(pos + 1)))
		{
			f1SetDecreaseRemove(pos, 1.0);
		}
		else
		{
			f1SetDecreaseRemove(pos, 0.0);
		}
	}

	private void NDIG10(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, NumberTheory.numberOfDigits(tokenValue));
	}

	private void NFACT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, NumberTheory.numberOfPrimeFactors(tokenValue));
	}

	private void ARCSEC(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.asec(tokenValue));
	}

	private void ARCCSC(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, MathFunctions.acosec(tokenValue));
	}

	private void GAMMA(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.gamma(tokenValue));
	}

	private void LAMBERT_W0(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.lambertW(tokenValue, 0.0));
	}

	private void LAMBERT_W1(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.lambertW(tokenValue, -1.0));
	}

	private void SGN_GAMMA(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.sgnGamma(tokenValue));
	}

	private void LOG_GAMMA(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.logGamma(tokenValue));
	}

	private void DI_GAMMA(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		f1SetDecreaseRemove(pos, SpecialFunctions.diGamma(tokenValue));
	}

	private void UDF_PARAM(int pos)
	{
		double result = double.NaN;
		double tokenValue = getTokenValue(pos + 1);
		int count = UDFVariadicParamsAtRunTime.Count;
		if (!double.IsNaN(tokenValue) && !double.IsPositiveInfinity(tokenValue) && !double.IsNegativeInfinity(tokenValue))
		{
			int num = (int)MathFunctions.integerPart(tokenValue);
			if (num == 0)
			{
				result = count;
			}
			else if (Math.Abs(num) <= count)
			{
				if (num >= 1)
				{
					result = UDFVariadicParamsAtRunTime[num - 1];
				}
				else if (num <= -1)
				{
					result = UDFVariadicParamsAtRunTime[count + num];
				}
			}
		}
		f1SetDecreaseRemove(pos, result);
	}

	private void LOG(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.log(tokenValue2, tokenValue));
	}

	private List<double> getNumbers(int pos)
	{
		List<double> list = new List<double>();
		int num = pos;
		int num2 = tokensList.Count - 1;
		bool flag = false;
		do
		{
			num++;
			org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[num];
			bool flag2 = false;
			if (token.tokenTypeId == 0 && token.tokenId == 1)
			{
				flag2 = true;
				list.Add(token.tokenValue);
			}
			if (num == num2 || !flag2)
			{
				flag = true;
			}
		}
		while (!flag);
		return list;
	}

	private void MOD(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.mod(tokenValue, tokenValue2));
	}

	private void BINOM_COEFF(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.binomCoeff(tokenValue, tokenValue2));
	}

	private void PERMUTATIONS(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.numberOfPermutations(tokenValue, tokenValue2));
	}

	private void BETA(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, SpecialFunctions.beta(tokenValue, tokenValue2));
	}

	private void LOG_BETA(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, SpecialFunctions.logBeta(tokenValue, tokenValue2));
	}

	private void BERNOULLI_NUMBER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.bernoulliNumber(tokenValue, tokenValue2));
	}

	private void STIRLING1_NUMBER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.Stirling1Number(tokenValue, tokenValue2));
	}

	private void STIRLING2_NUMBER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.Stirling2Number(tokenValue, tokenValue2));
	}

	private void WORPITZKY_NUMBER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.worpitzkyNumber(tokenValue, tokenValue2));
	}

	private void EULER_NUMBER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.eulerNumber(tokenValue, tokenValue2));
	}

	private void KRONECKER_DELTA(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.kroneckerDelta(tokenValue, tokenValue2));
	}

	private void EULER_POLYNOMIAL(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.eulerPolynomial(tokenValue, tokenValue2));
	}

	private void HARMONIC2_NUMBER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.harmonicNumber(tokenValue, tokenValue2));
	}

	private void ROUND(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		int places = (int)getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.round(tokenValue, places));
	}

	private void RND_VAR_UNIFORM_CONT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, ProbabilityDistributions.rndUniformContinuous(tokenValue, tokenValue2, ProbabilityDistributions.randomGenerator));
	}

	private void RND_VAR_UNIFORM_DISCR(int pos)
	{
		int a = (int)getTokenValue(pos + 1);
		int b = (int)getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, ProbabilityDistributions.rndInteger(a, b, ProbabilityDistributions.randomGenerator));
	}

	private void RND_NORMAL(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, ProbabilityDistributions.rndNormal(tokenValue, tokenValue2, ProbabilityDistributions.randomGenerator));
	}

	private void NDIG(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, NumberTheory.numberOfDigits(tokenValue, tokenValue2));
	}

	private void DIGIT10(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, NumberTheory.digitAtPosition(tokenValue, tokenValue2));
	}

	private void FACTVAL(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, NumberTheory.primeFactorValue(tokenValue, tokenValue2));
	}

	private void FACTEXP(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, NumberTheory.primeFactorExponent(tokenValue, tokenValue2));
	}

	private void ROOT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, MathFunctions.root(tokenValue, tokenValue2));
	}

	private void INC_GAMMA_LOWER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, SpecialFunctions.incompleteGammaLower(tokenValue, tokenValue2));
	}

	private void INC_GAMMA_UPPER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, SpecialFunctions.incompleteGammaUpper(tokenValue, tokenValue2));
	}

	private void REG_GAMMA_LOWER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, SpecialFunctions.regularizedGammaLowerP(tokenValue, tokenValue2));
	}

	private void REG_GAMMA_UPPER(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		f2SetDecreaseRemove(pos, SpecialFunctions.regularizedGammaUpperQ(tokenValue, tokenValue2));
	}

	private void IF_CONDITION(int pos)
	{
		FunctionParameter functionParameter = getFunctionParameters(pos, tokensList)[0];
		Expression expression = new Expression(functionParameter.paramStr, functionParameter.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: false, UDFExpression, UDFVariadicParamsAtRunTime);
		if (verboseMode)
		{
			expression.setVerboseMode();
		}
		ifSetRemove(pos, expression.calculate());
	}

	private void IFF(int pos)
	{
		List<FunctionParameter> functionParameters = getFunctionParameters(pos, tokensList);
		FunctionParameter functionParameter = functionParameters[0];
		int count = functionParameters.Count;
		int num = 1;
		double num2 = 0.0;
		bool flag = true;
		do
		{
			Expression expression = new Expression(functionParameter.paramStr, functionParameter.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: false, UDFExpression, UDFVariadicParamsAtRunTime);
			if (verboseMode)
			{
				expression.setVerboseMode();
			}
			flag = true;
			num2 = expression.calculate();
			if (num2 == 0.0 || double.IsNaN(num2))
			{
				num += 2;
				flag = false;
				if (num < count)
				{
					functionParameter = functionParameters[num - 1];
				}
			}
		}
		while (!flag && num < count);
		if (flag)
		{
			int num3 = num + 1;
			int index = pos + 1;
			int index2 = functionParameters[count - 1].toIndex + 1;
			tokensList[index].tokenLevel--;
			tokensList[index2].tokenLevel--;
			if (num3 < count)
			{
				index2 = functionParameters[count - 1].toIndex;
				index = functionParameters[num3].fromIndex - 1;
				for (int num4 = index2; num4 >= index; num4--)
				{
					tokensList.RemoveAt(num4);
				}
			}
			index = functionParameters[num3 - 1].fromIndex;
			index2 = functionParameters[num3 - 1].toIndex;
			for (int num4 = index; num4 <= index2; num4++)
			{
				tokensList[num4].tokenLevel--;
			}
			index2 = index - 1;
			index = pos;
			for (int num4 = index2; num4 >= index; num4--)
			{
				if (num4 != pos + 1)
				{
					tokensList.RemoveAt(num4);
				}
			}
		}
		else
		{
			int index2 = functionParameters[count - 1].toIndex + 1;
			int index = pos + 1;
			for (int num4 = index2; num4 >= index; num4--)
			{
				tokensList.RemoveAt(num4);
			}
			setToNumber(pos, double.NaN);
			tokensList[pos].tokenLevel--;
		}
	}

	private void IF(int pos)
	{
		double tokenValue = tokensList[pos + 1].tokenValue;
		double tokenValue2 = tokensList[pos + 2].tokenValue;
		double result = tokensList[pos + 3].tokenValue;
		if (tokenValue != 0.0)
		{
			result = tokenValue2;
		}
		if (tokenValue == double.NaN)
		{
			result = double.NaN;
		}
		f3SetDecreaseRemove(pos, result);
	}

	private void CHI(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, MathFunctions.chi(tokenValue, tokenValue2, tokenValue3));
	}

	private void CHI_LR(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, MathFunctions.chi_LR(tokenValue, tokenValue2, tokenValue3));
	}

	private void CHI_L(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, MathFunctions.chi_L(tokenValue, tokenValue2, tokenValue3));
	}

	private void CHI_R(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, MathFunctions.chi_R(tokenValue, tokenValue2, tokenValue3));
	}

	private void PDF_UNIFORM_CONT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, ProbabilityDistributions.pdfUniformContinuous(tokenValue, tokenValue2, tokenValue3));
	}

	private void CDF_UNIFORM_CONT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, ProbabilityDistributions.cdfUniformContinuous(tokenValue, tokenValue2, tokenValue3));
	}

	private void QNT_UNIFORM_CONT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, ProbabilityDistributions.qntUniformContinuous(tokenValue, tokenValue2, tokenValue3));
	}

	private void PDF_NORMAL(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, ProbabilityDistributions.pdfNormal(tokenValue, tokenValue2, tokenValue3));
	}

	private void CDF_NORMAL(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, ProbabilityDistributions.cdfNormal(tokenValue, tokenValue2, tokenValue3));
	}

	private void QNT_NORMAL(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, ProbabilityDistributions.qntNormal(tokenValue, tokenValue2, tokenValue3));
	}

	private void DIGIT(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, NumberTheory.digitAtPosition(tokenValue, tokenValue2, tokenValue3));
	}

	private void INC_BETA(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, SpecialFunctions.incompleteBeta(tokenValue2, tokenValue3, tokenValue));
	}

	private void REG_BETA(int pos)
	{
		double tokenValue = getTokenValue(pos + 1);
		double tokenValue2 = getTokenValue(pos + 2);
		double tokenValue3 = getTokenValue(pos + 3);
		f3SetDecreaseRemove(pos, SpecialFunctions.regularizedBeta(tokenValue2, tokenValue3, tokenValue));
	}

	private void updateMissingTokens(List<org.mariuszgromada.math.mxparser.parsertokens.Token> tokens, string keyWord, int tokenId, int tokenTypeId)
	{
		foreach (org.mariuszgromada.math.mxparser.parsertokens.Token token in tokens)
		{
			if (token.tokenTypeId == -1 && token.tokenStr.Equals(keyWord))
			{
				token.keyWord = keyWord;
				token.tokenId = tokenId;
				token.tokenTypeId = tokenTypeId;
			}
		}
	}

	private void updateMissingTokens(ArgumentParameter index, IterativeOperatorParameters iterParams)
	{
		if (index.presence == -1)
		{
			updateMissingTokens(iterParams.indexParam.tokens, iterParams.indexParam.paramStr, index.index, 101);
			updateMissingTokens(iterParams.fromParam.tokens, iterParams.indexParam.paramStr, index.index, 101);
			updateMissingTokens(iterParams.toParam.tokens, iterParams.indexParam.paramStr, index.index, 101);
			updateMissingTokens(iterParams.funParam.tokens, iterParams.indexParam.paramStr, index.index, 101);
		}
	}

	private void evalFromToDeltaParameters(ArgumentParameter index, IterativeOperatorParameters iterParams)
	{
		iterParams.fromExp = new Expression(iterParams.fromParam.paramStr, iterParams.fromParam.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: false, UDFExpression, UDFVariadicParamsAtRunTime);
		iterParams.toExp = new Expression(iterParams.toParam.paramStr, iterParams.toParam.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: false, UDFExpression, UDFVariadicParamsAtRunTime);
		iterParams.funExp = new Expression(iterParams.funParam.paramStr, iterParams.funParam.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		iterParams.deltaExp = null;
		if (verboseMode)
		{
			iterParams.fromExp.setVerboseMode();
			iterParams.toExp.setVerboseMode();
			iterParams.funExp.setVerboseMode();
		}
		iterParams.from = iterParams.fromExp.calculate();
		iterParams.to = iterParams.toExp.calculate();
		iterParams.delta = 1.0;
		if (iterParams.to < iterParams.from)
		{
			iterParams.delta = -1.0;
		}
		if (iterParams.withDelta)
		{
			iterParams.deltaExp = new Expression(iterParams.deltaParam.paramStr, iterParams.deltaParam.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
			if (index.presence == -1)
			{
				updateMissingTokens(iterParams.deltaParam.tokens, iterParams.indexParam.paramStr, index.index, 101);
			}
			if (verboseMode)
			{
				iterParams.deltaExp.setVerboseMode();
			}
			iterParams.delta = iterParams.deltaExp.calculate();
		}
	}

	private void SUM(int pos)
	{
		IterativeOperatorParameters iterativeOperatorParameters = new IterativeOperatorParameters(getFunctionParameters(pos, tokensList));
		ArgumentParameter paramArgument = getParamArgument(iterativeOperatorParameters.indexParam.paramStr);
		updateMissingTokens(paramArgument, iterativeOperatorParameters);
		evalFromToDeltaParameters(paramArgument, iterativeOperatorParameters);
		double result = NumberTheory.sigmaSummation(iterativeOperatorParameters.funExp, paramArgument.argument, iterativeOperatorParameters.from, iterativeOperatorParameters.to, iterativeOperatorParameters.delta);
		clearParamArgument(paramArgument);
		calcSetDecreaseRemove(pos, result, ulpRound: true);
	}

	private void PROD(int pos)
	{
		IterativeOperatorParameters iterativeOperatorParameters = new IterativeOperatorParameters(getFunctionParameters(pos, tokensList));
		ArgumentParameter paramArgument = getParamArgument(iterativeOperatorParameters.indexParam.paramStr);
		updateMissingTokens(paramArgument, iterativeOperatorParameters);
		evalFromToDeltaParameters(paramArgument, iterativeOperatorParameters);
		double result = NumberTheory.piProduct(iterativeOperatorParameters.funExp, paramArgument.argument, iterativeOperatorParameters.from, iterativeOperatorParameters.to, iterativeOperatorParameters.delta);
		clearParamArgument(paramArgument);
		calcSetDecreaseRemove(pos, result, ulpRound: true);
	}

	private void MIN(int pos)
	{
		IterativeOperatorParameters iterativeOperatorParameters = new IterativeOperatorParameters(getFunctionParameters(pos, tokensList));
		ArgumentParameter paramArgument = getParamArgument(iterativeOperatorParameters.indexParam.paramStr);
		updateMissingTokens(paramArgument, iterativeOperatorParameters);
		evalFromToDeltaParameters(paramArgument, iterativeOperatorParameters);
		double result = NumberTheory.min(iterativeOperatorParameters.funExp, paramArgument.argument, iterativeOperatorParameters.from, iterativeOperatorParameters.to, iterativeOperatorParameters.delta);
		clearParamArgument(paramArgument);
		calcSetDecreaseRemove(pos, result);
	}

	private void MAX(int pos)
	{
		IterativeOperatorParameters iterativeOperatorParameters = new IterativeOperatorParameters(getFunctionParameters(pos, tokensList));
		ArgumentParameter paramArgument = getParamArgument(iterativeOperatorParameters.indexParam.paramStr);
		updateMissingTokens(paramArgument, iterativeOperatorParameters);
		evalFromToDeltaParameters(paramArgument, iterativeOperatorParameters);
		double result = NumberTheory.max(iterativeOperatorParameters.funExp, paramArgument.argument, iterativeOperatorParameters.from, iterativeOperatorParameters.to, iterativeOperatorParameters.delta);
		clearParamArgument(paramArgument);
		calcSetDecreaseRemove(pos, result);
	}

	private void AVG(int pos)
	{
		IterativeOperatorParameters iterativeOperatorParameters = new IterativeOperatorParameters(getFunctionParameters(pos, tokensList));
		ArgumentParameter paramArgument = getParamArgument(iterativeOperatorParameters.indexParam.paramStr);
		updateMissingTokens(paramArgument, iterativeOperatorParameters);
		evalFromToDeltaParameters(paramArgument, iterativeOperatorParameters);
		double result = Statistics.avg(iterativeOperatorParameters.funExp, paramArgument.argument, iterativeOperatorParameters.from, iterativeOperatorParameters.to, iterativeOperatorParameters.delta);
		clearParamArgument(paramArgument);
		calcSetDecreaseRemove(pos, result, ulpRound: true);
	}

	private void VAR(int pos)
	{
		IterativeOperatorParameters iterativeOperatorParameters = new IterativeOperatorParameters(getFunctionParameters(pos, tokensList));
		ArgumentParameter paramArgument = getParamArgument(iterativeOperatorParameters.indexParam.paramStr);
		updateMissingTokens(paramArgument, iterativeOperatorParameters);
		evalFromToDeltaParameters(paramArgument, iterativeOperatorParameters);
		double result = Statistics.var(iterativeOperatorParameters.funExp, paramArgument.argument, iterativeOperatorParameters.from, iterativeOperatorParameters.to, iterativeOperatorParameters.delta);
		clearParamArgument(paramArgument);
		calcSetDecreaseRemove(pos, result, ulpRound: true);
	}

	private void STD(int pos)
	{
		IterativeOperatorParameters iterativeOperatorParameters = new IterativeOperatorParameters(getFunctionParameters(pos, tokensList));
		ArgumentParameter paramArgument = getParamArgument(iterativeOperatorParameters.indexParam.paramStr);
		updateMissingTokens(paramArgument, iterativeOperatorParameters);
		evalFromToDeltaParameters(paramArgument, iterativeOperatorParameters);
		double result = Statistics.std(iterativeOperatorParameters.funExp, paramArgument.argument, iterativeOperatorParameters.from, iterativeOperatorParameters.to, iterativeOperatorParameters.delta);
		clearParamArgument(paramArgument);
		calcSetDecreaseRemove(pos, result, ulpRound: true);
	}

	private void DERIVATIVE(int pos, int derivativeType)
	{
		List<FunctionParameter> functionParameters = getFunctionParameters(pos, tokensList);
		FunctionParameter functionParameter = functionParameters[0];
		FunctionParameter functionParameter2 = functionParameters[1];
		ArgumentParameter paramArgument = getParamArgument(functionParameter2.paramStr);
		if (paramArgument.presence == -1)
		{
			updateMissingTokens(functionParameter2.tokens, functionParameter2.paramStr, paramArgument.index, 101);
			updateMissingTokens(functionParameter.tokens, functionParameter2.paramStr, paramArgument.index, 101);
		}
		Expression f = new Expression(functionParameter.paramStr, functionParameter.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		double x = double.NaN;
		if (functionParameters.Count == 2 || functionParameters.Count == 4)
		{
			x = paramArgument.argument.getArgumentValue();
		}
		if (functionParameters.Count == 3 || functionParameters.Count == 5)
		{
			FunctionParameter functionParameter3 = functionParameters[2];
			if (paramArgument.presence == -1)
			{
				updateMissingTokens(functionParameter3.tokens, functionParameter2.paramStr, paramArgument.index, 101);
			}
			x = new Expression(functionParameter3.paramStr, functionParameter3.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime).calculate();
		}
		double eps = 1E-08;
		int maxSteps = 20;
		if (functionParameters.Count == 4 || functionParameters.Count == 5)
		{
			FunctionParameter functionParameter4;
			FunctionParameter functionParameter5;
			if (functionParameters.Count == 4)
			{
				functionParameter4 = functionParameters[2];
				functionParameter5 = functionParameters[3];
			}
			else
			{
				functionParameter4 = functionParameters[3];
				functionParameter5 = functionParameters[4];
			}
			if (paramArgument.presence == -1)
			{
				updateMissingTokens(functionParameter4.tokens, functionParameter2.paramStr, paramArgument.index, 101);
				updateMissingTokens(functionParameter5.tokens, functionParameter2.paramStr, paramArgument.index, 101);
			}
			Expression expression = new Expression(functionParameter4.paramStr, functionParameter4.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
			Expression expression2 = new Expression(functionParameter5.paramStr, functionParameter5.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
			eps = expression.calculate();
			maxSteps = (int)Math.Round(expression2.calculate());
		}
		switch (derivativeType)
		{
		case 3:
		{
			double result3 = Calculus.derivative(f, paramArgument.argument, x, 3, eps, maxSteps);
			calcSetDecreaseRemove(pos, result3);
			break;
		}
		case 1:
		{
			double result2 = Calculus.derivative(f, paramArgument.argument, x, 1, eps, maxSteps);
			calcSetDecreaseRemove(pos, result2);
			break;
		}
		default:
		{
			double result = Calculus.derivative(f, paramArgument.argument, x, 2, eps, maxSteps);
			calcSetDecreaseRemove(pos, result);
			break;
		}
		}
		clearParamArgument(paramArgument);
	}

	private void DERIVATIVE_NTH(int pos, int derivativeType)
	{
		List<FunctionParameter> functionParameters = getFunctionParameters(pos, tokensList);
		FunctionParameter functionParameter = functionParameters[0];
		FunctionParameter functionParameter2 = functionParameters[1];
		FunctionParameter functionParameter3 = functionParameters[2];
		ArgumentParameter paramArgument = getParamArgument(functionParameter3.paramStr);
		if (paramArgument.presence == -1)
		{
			updateMissingTokens(functionParameter3.tokens, functionParameter3.paramStr, paramArgument.index, 101);
			updateMissingTokens(functionParameter.tokens, functionParameter3.paramStr, paramArgument.index, 101);
			updateMissingTokens(functionParameter2.tokens, functionParameter3.paramStr, paramArgument.index, 101);
		}
		Expression f = new Expression(functionParameter.paramStr, functionParameter.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		double n = new Expression(functionParameter2.paramStr, functionParameter2.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime).calculate();
		double argumentValue = paramArgument.argument.getArgumentValue();
		double eps = 1E-06;
		int maxSteps = 20;
		if (functionParameters.Count == 5)
		{
			FunctionParameter functionParameter4 = functionParameters[3];
			FunctionParameter functionParameter5 = functionParameters[4];
			if (paramArgument.presence == -1)
			{
				updateMissingTokens(functionParameter4.tokens, functionParameter3.paramStr, paramArgument.index, 101);
				updateMissingTokens(functionParameter5.tokens, functionParameter3.paramStr, paramArgument.index, 101);
			}
			Expression expression = new Expression(functionParameter4.paramStr, functionParameter4.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
			Expression expression2 = new Expression(functionParameter5.paramStr, functionParameter5.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
			eps = expression.calculate();
			maxSteps = (int)Math.Round(expression2.calculate());
		}
		switch (derivativeType)
		{
		case 3:
		{
			double num = Calculus.derivativeNth(f, n, paramArgument.argument, argumentValue, 1, eps, maxSteps);
			double num2 = Calculus.derivativeNth(f, n, paramArgument.argument, argumentValue, 2, eps, maxSteps);
			calcSetDecreaseRemove(pos, (num + num2) / 2.0);
			break;
		}
		case 1:
		{
			double result2 = Calculus.derivativeNth(f, n, paramArgument.argument, argumentValue, 1, eps, maxSteps);
			calcSetDecreaseRemove(pos, result2);
			break;
		}
		default:
		{
			double result = Calculus.derivativeNth(f, n, paramArgument.argument, argumentValue, 2, eps, maxSteps);
			calcSetDecreaseRemove(pos, result);
			break;
		}
		}
		clearParamArgument(paramArgument);
	}

	private void INTEGRAL(int pos)
	{
		List<FunctionParameter> functionParameters = getFunctionParameters(pos, tokensList);
		FunctionParameter functionParameter = functionParameters[0];
		FunctionParameter functionParameter2 = functionParameters[1];
		FunctionParameter functionParameter3 = functionParameters[2];
		FunctionParameter functionParameter4 = functionParameters[3];
		ArgumentParameter paramArgument = getParamArgument(functionParameter2.paramStr);
		if (paramArgument.presence == -1)
		{
			updateMissingTokens(functionParameter2.tokens, functionParameter2.paramStr, paramArgument.index, 101);
			updateMissingTokens(functionParameter.tokens, functionParameter2.paramStr, paramArgument.index, 101);
			updateMissingTokens(functionParameter3.tokens, functionParameter2.paramStr, paramArgument.index, 101);
			updateMissingTokens(functionParameter4.tokens, functionParameter2.paramStr, paramArgument.index, 101);
		}
		Expression f = new Expression(functionParameter.paramStr, functionParameter.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		Expression expression = new Expression(functionParameter3.paramStr, functionParameter3.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		Expression expression2 = new Expression(functionParameter4.paramStr, functionParameter4.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		double eps = 1E-06;
		int maxSteps = 20;
		calcSetDecreaseRemove(pos, Calculus.integralTrapezoid(f, paramArgument.argument, expression.calculate(), expression2.calculate(), eps, maxSteps));
		clearParamArgument(paramArgument);
	}

	private void SOLVE(int pos)
	{
		List<FunctionParameter> functionParameters = getFunctionParameters(pos, tokensList);
		FunctionParameter functionParameter = functionParameters[0];
		FunctionParameter functionParameter2 = functionParameters[1];
		FunctionParameter functionParameter3 = functionParameters[2];
		FunctionParameter functionParameter4 = functionParameters[3];
		ArgumentParameter paramArgument = getParamArgument(functionParameter2.paramStr);
		if (paramArgument.presence == -1)
		{
			updateMissingTokens(functionParameter2.tokens, functionParameter2.paramStr, paramArgument.index, 101);
			updateMissingTokens(functionParameter.tokens, functionParameter2.paramStr, paramArgument.index, 101);
			updateMissingTokens(functionParameter3.tokens, functionParameter2.paramStr, paramArgument.index, 101);
			updateMissingTokens(functionParameter4.tokens, functionParameter2.paramStr, paramArgument.index, 101);
		}
		Expression f = new Expression(functionParameter.paramStr, functionParameter.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		Expression expression = new Expression(functionParameter3.paramStr, functionParameter3.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		Expression expression2 = new Expression(functionParameter4.paramStr, functionParameter4.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		double eps = 1E-09;
		int num = 100;
		calcSetDecreaseRemove(pos, Calculus.solveBrent(f, paramArgument.argument, expression.calculate(), expression2.calculate(), eps, num));
		clearParamArgument(paramArgument);
	}

	private void FORWARD_DIFFERENCE(int pos)
	{
		List<FunctionParameter> functionParameters = getFunctionParameters(pos, tokensList);
		FunctionParameter functionParameter = functionParameters[0];
		FunctionParameter functionParameter2 = functionParameters[1];
		ArgumentParameter paramArgument = getParamArgument(functionParameter2.paramStr);
		Expression expression = new Expression(functionParameter.paramStr, functionParameter.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		if (verboseMode)
		{
			expression.setVerboseMode();
		}
		double h = 1.0;
		if (functionParameters.Count == 3)
		{
			FunctionParameter functionParameter3 = functionParameters[2];
			Expression expression2 = new Expression(functionParameter3.paramStr, functionParameter3.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
			if (verboseMode)
			{
				expression2.setVerboseMode();
			}
			h = expression2.calculate();
		}
		calcSetDecreaseRemove(pos, Calculus.forwardDifference(expression, h, paramArgument.argument));
		clearParamArgument(paramArgument);
	}

	private void BACKWARD_DIFFERENCE(int pos)
	{
		List<FunctionParameter> functionParameters = getFunctionParameters(pos, tokensList);
		FunctionParameter functionParameter = functionParameters[0];
		FunctionParameter functionParameter2 = functionParameters[1];
		ArgumentParameter paramArgument = getParamArgument(functionParameter2.paramStr);
		Expression expression = new Expression(functionParameter.paramStr, functionParameter.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
		if (verboseMode)
		{
			expression.setVerboseMode();
		}
		double h = 1.0;
		if (functionParameters.Count == 3)
		{
			FunctionParameter functionParameter3 = functionParameters[2];
			Expression expression2 = new Expression(functionParameter3.paramStr, functionParameter3.tokens, argumentsList, functionsList, constantsList, disableUlpRounding: true, UDFExpression, UDFVariadicParamsAtRunTime);
			if (verboseMode)
			{
				expression2.setVerboseMode();
			}
			h = expression2.calculate();
		}
		calcSetDecreaseRemove(pos, Calculus.backwardDifference(expression, h, paramArgument.argument));
		clearParamArgument(paramArgument);
	}

	private void MIN_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, NumberTheory.min(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void MAX_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, NumberTheory.max(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void SUM_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, NumberTheory.sum(mXparser.arrayList2double(numbers)), numbers.Count, ulpRound: true);
	}

	private void PROD_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, NumberTheory.prod(mXparser.arrayList2double(numbers)), numbers.Count, ulpRound: true);
	}

	private void AVG_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, Statistics.avg(mXparser.arrayList2double(numbers)), numbers.Count, ulpRound: true);
	}

	private void VAR_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, Statistics.var(mXparser.arrayList2double(numbers)), numbers.Count, ulpRound: true);
	}

	private void STD_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, Statistics.std(mXparser.arrayList2double(numbers)), numbers.Count, ulpRound: true);
	}

	private void CONTINUED_FRACTION(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, MathFunctions.continuedFraction(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void CONTINUED_POLYNOMIAL(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, MathFunctions.continuedPolynomial(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void GCD(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, NumberTheory.gcd(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void LCM(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, NumberTheory.lcm(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void RND_LIST(int pos)
	{
		List<double> numbers = getNumbers(pos);
		int index = ProbabilityDistributions.rndIndex(numbers.Count, ProbabilityDistributions.randomGenerator);
		variadicSetDecreaseRemove(pos, numbers[index], numbers.Count);
	}

	private void COALESCE(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, MathFunctions.coalesce(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void OR_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, BooleanAlgebra.orVariadic(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void AND_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, BooleanAlgebra.andVariadic(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void XOR_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, BooleanAlgebra.xorVariadic(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void ARGMIN_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, NumberTheory.argmin(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void ARGMAX_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, NumberTheory.argmax(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void MEDIAN_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, Statistics.median(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void MODE_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, Statistics.mode(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void BASE_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, NumberTheory.convOthBase2Decimal(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void NDIST_VARIADIC(int pos)
	{
		List<double> numbers = getNumbers(pos);
		variadicSetDecreaseRemove(pos, NumberTheory.numberOfDistValues(mXparser.arrayList2double(numbers)), numbers.Count);
	}

	private void COMMA(int pos)
	{
		tokensList.RemoveAt(pos);
	}

	private void PARENTHESES(int lPos, int rPos)
	{
		for (int i = lPos; i <= rPos; i++)
		{
			tokensList[i].tokenLevel--;
		}
		tokensList.RemoveAt(rPos);
		tokensList.RemoveAt(lPos);
	}

	public bool checkLexSyntax()
	{
		bool result = true;
		recursionCallsCounter = 0;
		if (expressionString.Length == 0)
		{
			result = false;
			errorMessage = "Empty expression string\n";
			return result;
		}
		SyntaxChecker syntaxChecker = new SyntaxChecker(new MemoryStream(Encoding.UTF8.GetBytes(expressionString)));
		try
		{
			syntaxChecker.checkSyntax();
		}
		catch (Exception ex)
		{
			result = false;
			errorMessage = "lexical error \n\n" + ex.Message + "\n";
		}
		return result;
	}

	public bool checkSyntax()
	{
		return checkSyntax("[" + expressionString + "] ", functionWithBodyExt: false);
	}

	private int checkCalculusParameter(string param)
	{
		int num = 0;
		foreach (KeyWord keyWords in keyWordsList)
		{
			if (keyWords.wordTypeId != 101 && param.Equals(keyWords.wordString))
			{
				num++;
			}
		}
		return num;
	}

	private bool checkIfKnownArgument(FunctionParameter param)
	{
		if (param.tokens.Count > 1)
		{
			return false;
		}
		if (param.tokens[0].tokenTypeId != 101)
		{
			return false;
		}
		return true;
	}

	private bool checkIfUnknownToken(FunctionParameter param)
	{
		if (param.tokens.Count > 1)
		{
			return false;
		}
		if (param.tokens[0].tokenTypeId != -1)
		{
			return false;
		}
		return true;
	}

	private bool checkSyntax(string level, bool functionWithBodyExt)
	{
		if (!expressionWasModified && syntaxStatus && optionsChangesetNumber == mXparser.optionsChangesetNumber)
		{
			errorMessage = level + "already checked - no errors!\n";
			recursionCallPending = false;
			return true;
		}
		optionsChangesetNumber = mXparser.optionsChangesetNumber;
		if (functionWithBodyExt)
		{
			syntaxStatus = true;
			recursionCallPending = false;
			expressionWasModified = false;
			errorMessage = errorMessage + level + "function with extended body - assuming no errors.\n";
			return true;
		}
		recursionCallPending = true;
		errorMessage = level + "checking ...\n";
		bool flag = true;
		if (expressionString.Length == 0)
		{
			flag = false;
			errorMessage = errorMessage + level + "Empty expression string\n";
			syntaxStatus = flag;
			recursionCallPending = false;
			return flag;
		}
		SyntaxChecker syntaxChecker = new SyntaxChecker(new MemoryStream(Encoding.UTF8.GetBytes(expressionString)));
		try
		{
			syntaxChecker.checkSyntax();
			tokenizeExpressionString();
			keyWordsList.Sort(new KwStrComparator());
			for (int i = 1; i < keyWordsList.Count; i++)
			{
				string wordString = keyWordsList[i - 1].wordString;
				string wordString2 = keyWordsList[i].wordString;
				if (wordString.Equals(wordString2))
				{
					flag = false;
					errorMessage = errorMessage + level + "(" + wordString + ") Duplicated <KEYWORD>.\n";
				}
			}
			int count = initialTokens.Count;
			Stack<SyntaxStackElement> stack = new Stack<SyntaxStackElement>();
			for (int j = 0; j < count; j++)
			{
				org.mariuszgromada.math.mxparser.parsertokens.Token token = initialTokens[j];
				string text = "(" + token.tokenStr + ", " + j + ") ";
				if (token.tokenTypeId == 101)
				{
					Argument argument = getArgument(token.tokenId);
					if (getParametersNumber(j) >= 0)
					{
						flag = false;
						errorMessage = errorMessage + level + text + "<ARGUMENT> was expected.\n";
					}
					else if (argument.getArgumentType() == 2 && argument.argumentExpression != this && !argument.argumentExpression.recursionCallPending)
					{
						bool flag2 = argument.argumentExpression.checkSyntax(level + "-> [" + token.tokenStr + "] = [" + argument.argumentExpression.getExpressionString() + "] ", functionWithBodyExt: false);
						flag &= flag2;
						errorMessage = errorMessage + level + text + "checking dependent argument ...\n" + argument.argumentExpression.getErrorMessage();
					}
				}
				if (token.tokenTypeId == 102)
				{
					Argument argument2 = getArgument(token.tokenId);
					if (getParametersNumber(j) != 1)
					{
						flag = false;
						errorMessage = errorMessage + level + text + "<RECURSIVE_ARGUMENT> expecting 1 parameter.\n";
					}
					else if (argument2.argumentExpression != this && !argument2.argumentExpression.recursionCallPending)
					{
						bool flag3 = argument2.argumentExpression.checkSyntax(level + "-> [" + token.tokenStr + "] = [" + argument2.argumentExpression.getExpressionString() + "] ", functionWithBodyExt: false);
						flag &= flag3;
						errorMessage = errorMessage + level + text + "checking recursive argument ...\n" + argument2.argumentExpression.getErrorMessage();
					}
				}
				if (token.tokenTypeId == -1)
				{
					bool flag4 = false;
					foreach (SyntaxStackElement item in stack)
					{
						if (item.tokenStr.Equals(token.tokenStr))
						{
							flag4 = true;
						}
					}
					if (!flag4)
					{
						flag = false;
						errorMessage = errorMessage + level + text + "invalid <TOKEN>.\n";
					}
				}
				if (token.tokenTypeId == 103)
				{
					Function function = getFunction(token.tokenId);
					function.checkRecursiveMode();
					int parametersNumber = getParametersNumber(j);
					int parametersNumber2 = function.getParametersNumber();
					if (parametersNumber == 0)
					{
						flag = false;
						errorMessage = errorMessage + level + text + "<USER_DEFINED_FUNCTION> expecting at least one argument.\n";
					}
					else if (!function.isVariadic && parametersNumber2 != parametersNumber)
					{
						flag = false;
						errorMessage = errorMessage + level + text + "<USER_DEFINED_FUNCTION> expecting " + parametersNumber2 + " arguments.\n";
					}
					else if (function.functionExpression != this && !function.functionExpression.recursionCallPending)
					{
						bool flag5 = ((function.getFunctionBodyType() != 1) ? function.functionExpression.checkSyntax(level + "-> [" + token.tokenStr + "] = [" + function.functionExpression.getExpressionString() + "] ", functionWithBodyExt: true) : function.functionExpression.checkSyntax(level + "-> [" + token.tokenStr + "] = [" + function.functionExpression.getExpressionString() + "] ", functionWithBodyExt: false));
						flag &= flag5;
						if (function.isVariadic)
						{
							errorMessage = errorMessage + level + text + "checking variadic user defined function ...\n" + function.functionExpression.getErrorMessage();
						}
						else
						{
							errorMessage = errorMessage + level + text + "checking user defined function ...\n" + function.functionExpression.getErrorMessage();
						}
					}
				}
				if (token.tokenTypeId == 9 && getParametersNumber(j) >= 0)
				{
					flag = false;
					errorMessage = errorMessage + level + text + "<CONSTANT> was expected.\n";
				}
				if (token.tokenTypeId == 104 && getParametersNumber(j) >= 0)
				{
					flag = false;
					errorMessage = errorMessage + level + text + "<USER_DEFINED_CONSTANT> was expected.\n";
				}
				if (token.tokenTypeId == 4 && getParametersNumber(j) != 1)
				{
					flag = false;
					errorMessage = errorMessage + level + text + "<FUNCTION> expecting 1 argument.\n";
				}
				if (token.tokenTypeId == 5 && getParametersNumber(j) != 2)
				{
					flag = false;
					errorMessage = errorMessage + level + text + "<FUNCTION> expecting 2 arguments.\n";
				}
				if (token.tokenTypeId == 6 && getParametersNumber(j) != 3)
				{
					flag = false;
					errorMessage = errorMessage + level + text + "<FUNCTION> expecting 3 arguments.\n";
				}
				if (token.tokenTypeId == 8)
				{
					int parametersNumber3 = getParametersNumber(j);
					List<FunctionParameter> list = null;
					if (parametersNumber3 > 0)
					{
						list = getFunctionParameters(j, initialTokens);
					}
					if (token.tokenId == 6 || token.tokenId == 7 || token.tokenId == 8)
					{
						switch (parametersNumber3)
						{
						default:
							flag = false;
							errorMessage = errorMessage + level + text + "<DERIVATIVE> expecting 2 or 3 or 4 or 5 calculus parameters.\n";
							break;
						case 2:
						case 4:
						{
							FunctionParameter param = list[1];
							if (!checkIfKnownArgument(param))
							{
								flag = false;
								errorMessage = errorMessage + level + text + "<DERIVATIVE> argument was expected.\n";
							}
							break;
						}
						case 3:
						case 5:
						{
							FunctionParameter functionParameter = list[1];
							SyntaxStackElement syntaxStackElement = new SyntaxStackElement(functionParameter.paramStr, token.tokenLevel + 1);
							stack.Push(syntaxStackElement);
							int num = checkCalculusParameter(syntaxStackElement.tokenStr);
							if (num > 0)
							{
								flag = false;
								errorMessage = errorMessage + level + text + "<DERIVATIVE> Found duplicated key words for calculus parameter (" + syntaxStackElement.tokenStr + ", " + num + ").\n";
							}
							if (!checkIfKnownArgument(functionParameter) && !checkIfUnknownToken(functionParameter))
							{
								flag = false;
								errorMessage = errorMessage + level + text + "<DERIVATIVE> One token (argument or unknown) was expected.\n";
							}
							break;
						}
						}
					}
					if (token.tokenId == 9)
					{
						if (parametersNumber3 != 3 && parametersNumber3 != 5)
						{
							flag = false;
							errorMessage = errorMessage + level + text + "<NTH_DERIVATIVE> expecting 3 or 5 calculus arguments.\n";
						}
						else
						{
							FunctionParameter param2 = list[2];
							if (!checkIfKnownArgument(param2))
							{
								flag = false;
								errorMessage = errorMessage + level + text + "<DERIVATIVE> argument was expected.\n";
							}
						}
					}
					if (token.tokenId == 5 || token.tokenId == 17)
					{
						if (parametersNumber3 != 4)
						{
							flag = false;
							errorMessage = errorMessage + level + text + "<INTEGRAL/SOLVE> expecting 4 calculus arguments.\n";
						}
						else
						{
							FunctionParameter functionParameter2 = list[1];
							SyntaxStackElement syntaxStackElement = new SyntaxStackElement(functionParameter2.paramStr, token.tokenLevel + 1);
							stack.Push(syntaxStackElement);
							int num2 = checkCalculusParameter(syntaxStackElement.tokenStr);
							if (num2 > 0)
							{
								flag = false;
								errorMessage = errorMessage + level + text + "Found duplicated key words for calculus parameter (" + syntaxStackElement.tokenStr + ", " + num2 + ").\n";
							}
							if (!checkIfKnownArgument(functionParameter2) && !checkIfUnknownToken(functionParameter2))
							{
								flag = false;
								errorMessage = errorMessage + level + text + "One token (argument or unknown) was expected.\n";
							}
						}
					}
					if (token.tokenId == 3 || token.tokenId == 1 || token.tokenId == 15 || token.tokenId == 16 || token.tokenId == 12 || token.tokenId == 13 || token.tokenId == 14)
					{
						if (parametersNumber3 != 4 && parametersNumber3 != 5)
						{
							flag = false;
							errorMessage = errorMessage + level + text + "<ITER_OPERATOR> expecting 4 or 5 calculus arguments.\n";
						}
						else
						{
							FunctionParameter functionParameter3 = list[0];
							SyntaxStackElement syntaxStackElement = new SyntaxStackElement(functionParameter3.paramStr, token.tokenLevel + 1);
							stack.Push(syntaxStackElement);
							int num3 = checkCalculusParameter(syntaxStackElement.tokenStr);
							if (num3 > 0)
							{
								flag = false;
								errorMessage = errorMessage + level + text + "Found duplicated key words for calculus parameter (" + syntaxStackElement.tokenStr + ", " + num3 + ").\n";
							}
							if (!checkIfKnownArgument(functionParameter3) && !checkIfUnknownToken(functionParameter3))
							{
								flag = false;
								errorMessage = errorMessage + level + text + "One token (argument or unknown) was expected.\n";
							}
						}
					}
					if (token.tokenId == 10 || token.tokenId == 11)
					{
						if (parametersNumber3 != 2 && parametersNumber3 != 3)
						{
							flag = false;
							errorMessage = errorMessage + level + text + "<DIFF> expecting 2 or 3 arguments.\n";
						}
						else
						{
							FunctionParameter param3 = list[1];
							if (!checkIfKnownArgument(param3))
							{
								flag = false;
								errorMessage = errorMessage + level + text + "<DIFF> argument was expected.\n";
							}
						}
					}
				}
				if (token.tokenTypeId == 7)
				{
					int parametersNumber4 = getParametersNumber(j);
					if (parametersNumber4 < 1)
					{
						flag = false;
						errorMessage = errorMessage + level + text + "At least one argument was expected.\n";
					}
					if (token.tokenId == 1 && (parametersNumber4 % 2 != 0 || parametersNumber4 < 2))
					{
						flag = false;
						errorMessage = errorMessage + level + text + "Expecting parity number of arguments.\n";
					}
				}
				if (token.tokenTypeId == 20 && token.tokenId == 2 && stack.Count > 0 && token.tokenLevel == stack.Peek().tokenLevel)
				{
					stack.Pop();
				}
			}
		}
		catch (Exception ex)
		{
			flag = false;
			errorMessage = errorMessage + level + "lexical error \n\n" + ex.Message + "\n";
		}
		if (flag)
		{
			errorMessage = errorMessage + level + "no errors.\n";
			expressionWasModified = false;
		}
		else
		{
			errorMessage = errorMessage + level + "errors were found.\n";
			expressionWasModified = true;
		}
		syntaxStatus = flag;
		recursionCallPending = false;
		return flag;
	}

	public double calculate()
	{
		computingTime = 0.0;
		long num = mXparser.currentTimeMillis();
		if (verboseMode)
		{
			printSystemInfo("\n", withExpressionString: false);
			printSystemInfo("\n", withExpressionString: true);
			printSystemInfo("Starting ...\n", withExpressionString: true);
			showArguments();
		}
		if (expressionWasModified || !syntaxStatus)
		{
			syntaxStatus = checkSyntax();
		}
		if (!syntaxStatus)
		{
			errorMessage += "Problem with expression syntax\n";
			if (verboseMode)
			{
				printSystemInfo("syntaxStatus == SYNTAX_ERROR_OR_STATUS_UNKNOWN, returning Double.NaN\n", withExpressionString: false);
			}
			recursionCallsCounter = 0;
			return double.NaN;
		}
		if (recursionCallsCounter == 0 || internalClone)
		{
			copyInitialTokens();
		}
		if (tokensList.Count == 0)
		{
			errorMessage += "Empty expression\n";
			if (verboseMode)
			{
				printSystemInfo("tokensList.size() == 0, returning Double.NaN\n", withExpressionString: false);
			}
			recursionCallsCounter = 0;
			return double.NaN;
		}
		if (recursionCallsCounter >= mXparser.MAX_RECURSION_CALLS)
		{
			errorMessage += "recursionCallsCounter >= MAX_RECURSION_CALLS\n";
			if (verboseMode)
			{
				printSystemInfo("recursionCallsCounter >= mXparser.MAX_RECURSION_CALLS, returning Double.NaN\n", withExpressionString: false);
				printSystemInfo("recursionCallsCounter = " + recursionCallsCounter + "\n", withExpressionString: false);
				printSystemInfo("mXparser.MAX_RECURSION_CALLS = " + mXparser.MAX_RECURSION_CALLS + "\n", withExpressionString: false);
			}
			recursionCallsCounter = 0;
			errorMessage = errorMessage + "\n[" + description + "][" + expressionString + "] Maximum recursion calls reached.\n";
			return double.NaN;
		}
		recursionCallsCounter++;
		List<int> list = null;
		int num2 = 0;
		if (verboseMode)
		{
			printSystemInfo("Starting calculation loop\n", withExpressionString: true);
		}
		do
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				errorMessage += "\nCancel request - finishing";
				return double.NaN;
			}
			int count = tokensList.Count;
			int num3 = -1;
			int num4 = -1;
			int num5 = -1;
			int num6 = -1;
			int num7 = -1;
			int num8 = -1;
			int num9 = -1;
			int num10 = -1;
			int num11 = -1;
			int num12 = -1;
			int num13 = -1;
			int num14 = -1;
			int num15 = -1;
			int num16 = -1;
			int num17 = -1;
			int num18 = -1;
			int num19 = -1;
			int num20 = -1;
			int num21 = -1;
			int num22 = -1;
			int num23 = -1;
			int num24 = -1;
			int num25 = 0;
			int num26 = -1;
			int num27 = -1;
			int num28 = -1;
			int num29 = -1;
			int num30 = -1;
			int num31 = -1;
			int num32 = -1;
			int num33 = -1;
			int num34 = -1;
			int num35 = -1;
			int num36 = -1;
			int num37 = -1;
			int num38 = -1;
			int num39 = -1;
			do
			{
				num39++;
				org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[num39];
				if (token.tokenTypeId == 8)
				{
					num6 = num39;
				}
				else if (token.tokenTypeId == 6 && token.tokenId == 1)
				{
					num7 = num39;
				}
				else if (token.tokenTypeId == 7 && token.tokenId == 1)
				{
					num8 = num39;
				}
			}
			while (num39 < count - 1 && num6 < 0 && num7 < 0 && num8 < 0);
			if (num6 < 0 && num7 < 0 && num8 < 0)
			{
				for (int i = 0; i < count; i++)
				{
					org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[i];
					if (token.tokenLevel > num3)
					{
						num3 = tokensList[i].tokenLevel;
						num4 = i;
					}
					if (token.tokenTypeId == 101)
					{
						if (argumentsList[tokensList[i].tokenId].argumentType == 1)
						{
							FREE_ARGUMENT(i);
						}
						else
						{
							num11 = i;
						}
					}
					else if (token.tokenTypeId == 9)
					{
						CONSTANT(i);
					}
					else if (token.tokenTypeId == 12)
					{
						UNIT(i);
					}
					else if (token.tokenTypeId == 104)
					{
						USER_CONSTANT(i);
					}
					else if (token.tokenTypeId == 10)
					{
						RANDOM_VARIABLE(i);
					}
				}
				if (num4 < 0)
				{
					errorMessage += "\nInternal error / strange token level - finishing";
					return double.NaN;
				}
				if (num11 >= 0)
				{
					bool flag;
					do
					{
						flag = false;
						int count2 = tokensList.Count;
						for (int i = 0; i < count2; i++)
						{
							org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[i];
							if (token.tokenTypeId == 101 && argumentsList[tokensList[i].tokenId].argumentType == 2)
							{
								DEPENDENT_ARGUMENT(i);
								flag = true;
								break;
							}
						}
					}
					while (flag);
				}
				else
				{
					int i;
					for (i = num4; i < count && num3 == tokensList[i].tokenLevel; i++)
					{
					}
					num5 = i - 1;
					if (verboseMode)
					{
						printSystemInfo("Parsing (" + num4 + ", " + num5 + ") ", withExpressionString: true);
						showParsing(num4, num5);
					}
					for (int j = num4; j <= num5; j++)
					{
						bool flag2 = false;
						bool flag3 = false;
						org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[j];
						if (j - 1 >= 0 && tokensList[j - 1].tokenTypeId == 0)
						{
							flag2 = true;
						}
						if (j + 1 < count && tokensList[j + 1].tokenTypeId == 0)
						{
							flag3 = true;
						}
						if (token.tokenTypeId == 102 && num10 < 0)
						{
							num10 = j;
						}
						else if (token.tokenTypeId == 7 && num9 < 0)
						{
							num9 = j;
						}
						else if (token.tokenTypeId == 6 && num12 < 0)
						{
							num12 = j;
						}
						else if (token.tokenTypeId == 5 && num13 < 0)
						{
							num13 = j;
						}
						else if (token.tokenTypeId == 4 && num14 < 0)
						{
							num14 = j;
						}
						else if (token.tokenTypeId == 103 && num15 < 0)
						{
							num15 = j;
						}
						else if (token.tokenTypeId == 1)
						{
							if (token.tokenId == 5 && (flag2 & flag3))
							{
								num20 = j;
								num25++;
							}
							else if (token.tokenId == 9 && (flag2 & flag3))
							{
								num21 = j;
							}
							else if ((token.tokenId == 6 && num22 < 0) & flag2)
							{
								num22 = j;
							}
							else if ((token.tokenId == 8 && num24 < 0) & flag2)
							{
								num24 = j;
							}
							else if (token.tokenId == 7 && num23 < 0 && (flag2 & flag3))
							{
								num23 = j;
							}
							else if ((token.tokenId == 1 && num16 < 0) & flag3)
							{
								num16 = j;
							}
							else if ((token.tokenId == 2 && num17 < 0) & flag3)
							{
								num17 = j;
							}
							else if (token.tokenId == 3 && num18 < 0 && (flag2 & flag3))
							{
								num18 = j;
							}
							else if (token.tokenId == 4 && num19 < 0 && (flag2 & flag3))
							{
								num19 = j;
							}
						}
						else if ((token.tokenTypeId == 2 && token.tokenId == 11 && num26 < 0) & flag3)
						{
							num26 = j;
						}
						else if (token.tokenTypeId == 2 && num27 < 0 && (flag2 & flag3))
						{
							num27 = j;
						}
						else if (token.tokenTypeId == 3)
						{
							if (token.tokenId == 1 && num28 < 0 && (flag2 & flag3))
							{
								num28 = j;
							}
							else if (token.tokenId == 2 && num29 < 0 && (flag2 & flag3))
							{
								num29 = j;
							}
							else if (token.tokenId == 3 && num30 < 0 && (flag2 & flag3))
							{
								num30 = j;
							}
							else if (token.tokenId == 4 && num31 < 0 && (flag2 & flag3))
							{
								num31 = j;
							}
							else if (token.tokenId == 5 && num32 < 0 && (flag2 & flag3))
							{
								num32 = j;
							}
							else if (token.tokenId == 6 && num33 < 0 && (flag2 & flag3))
							{
								num33 = j;
							}
						}
						else if (token.tokenTypeId == 11)
						{
							if ((token.tokenId == 1 && num38 < 0) & flag3)
							{
								num38 = j;
							}
							else if (num37 < 0 && (flag2 & flag3))
							{
								num37 = j;
							}
						}
						else
						{
							if (token.tokenTypeId != 20)
							{
								continue;
							}
							if (token.tokenId == 3)
							{
								if (num34 < 0)
								{
									list = new List<int>();
								}
								list.Add(j);
								num34 = j;
							}
							else if (token.tokenId == 1 && num35 < 0)
							{
								num35 = j;
							}
							else if (token.tokenId == 2 && num36 < 0)
							{
								num36 = j;
							}
						}
					}
					if (num25 > 1)
					{
						num20 = -1;
						num39 = num5 + 1;
						do
						{
							num39--;
							org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[num39];
							if (token.tokenTypeId == 1 && token.tokenId == 5)
							{
								num20 = num39;
							}
						}
						while (num39 > num4 && num20 == -1);
					}
				}
			}
			if (num6 >= 0)
			{
				calculusCalc(num6);
			}
			else if (num7 >= 0)
			{
				IF_CONDITION(num7);
			}
			else if (num8 >= 0)
			{
				IFF(num8);
			}
			else if (num10 >= 0)
			{
				RECURSIVE_ARGUMENT(num10);
			}
			else if (num9 >= 0)
			{
				variadicFunCalc(num9);
			}
			else if (num12 >= 0)
			{
				f3ArgCalc(num12);
			}
			else if (num13 >= 0)
			{
				f2ArgCalc(num13);
			}
			else if (num14 >= 0)
			{
				f1ArgCalc(num14);
			}
			else if (num15 >= 0)
			{
				USER_FUNCTION(num15);
			}
			else if (num21 >= 0)
			{
				TETRATION(num21);
			}
			else if (num20 >= 0)
			{
				POWER(num20);
			}
			else if (num22 >= 0)
			{
				FACT(num22);
			}
			else if (num24 >= 0)
			{
				PERC(num24);
			}
			else if (num23 >= 0)
			{
				MODULO(num23);
			}
			else if (num26 >= 0)
			{
				NEG(num26);
			}
			else if (num38 >= 0)
			{
				BITWISE_COMPL(num38);
			}
			else if (num18 >= 0 || num19 >= 0)
			{
				if (num18 >= 0 && num19 >= 0)
				{
					if (num18 <= num19)
					{
						MULTIPLY(num18);
					}
					else
					{
						DIVIDE(num19);
					}
				}
				else if (num18 >= 0)
				{
					MULTIPLY(num18);
				}
				else
				{
					DIVIDE(num19);
				}
			}
			else if (num17 >= 0 || num16 >= 0)
			{
				if (num17 >= 0 && num16 >= 0)
				{
					if (num17 <= num16)
					{
						MINUS(num17);
					}
					else
					{
						PLUS(num16);
					}
				}
				else if (num17 >= 0)
				{
					MINUS(num17);
				}
				else
				{
					PLUS(num16);
				}
			}
			else if (num29 >= 0)
			{
				NEQ(num29);
			}
			else if (num28 >= 0)
			{
				EQ(num28);
			}
			else if (num30 >= 0)
			{
				LT(num30);
			}
			else if (num31 >= 0)
			{
				GT(num31);
			}
			else if (num32 >= 0)
			{
				LEQ(num32);
			}
			else if (num33 >= 0)
			{
				GEQ(num33);
			}
			else if (num34 >= 0)
			{
				for (int num40 = list.Count - 1; num40 >= 0; num40--)
				{
					COMMA(list[num40]);
				}
			}
			else if (num27 >= 0)
			{
				bolCalc(num27);
			}
			else if (num37 >= 0)
			{
				bitwiseCalc(num37);
			}
			else if (num35 >= 0 && num36 > num35)
			{
				PARENTHESES(num35, num36);
			}
			else if (tokensList.Count > 1)
			{
				errorMessage = errorMessage + "\n[" + description + "][" + expressionString + "] Fatal error - not know what to do with tokens while calculate().\n";
			}
			if (verboseMode)
			{
				showParsing(0, tokensList.Count - 1);
				printSystemInfo(" done\n", withExpressionString: false);
			}
			num2 = ((tokensList.Count == count) ? (num2 + 1) : 0);
			if (num2 > 10)
			{
				errorMessage += "\nInternal error, do not know what to do with the token, probably mXparser bug, please report - finishing";
				return double.NaN;
			}
		}
		while (tokensList.Count > 1);
		if (verboseMode)
		{
			printSystemInfo("Calculated value: " + tokensList[0].tokenValue + "\n", withExpressionString: true);
			printSystemInfo("Exiting\n", withExpressionString: true);
			printSystemInfo("\n", withExpressionString: false);
		}
		long num41 = mXparser.currentTimeMillis();
		computingTime = (double)(num41 - num) / 1000.0;
		recursionCallsCounter = 0;
		double num42 = tokensList[0].tokenValue;
		if (mXparser.almostIntRounding)
		{
			double num43 = Math.Round(num42);
			if (Math.Abs(num42 - num43) <= BinaryRelations.getEpsilon())
			{
				num42 = num43;
			}
		}
		return num42;
	}

	private void f1ArgCalc(int pos)
	{
		switch (tokensList[pos].tokenId)
		{
		case 1:
			SIN(pos);
			break;
		case 2:
			COS(pos);
			break;
		case 3:
			TAN(pos);
			break;
		case 4:
			CTAN(pos);
			break;
		case 5:
			SEC(pos);
			break;
		case 6:
			COSEC(pos);
			break;
		case 7:
			ASIN(pos);
			break;
		case 8:
			ACOS(pos);
			break;
		case 9:
			ATAN(pos);
			break;
		case 10:
			ACTAN(pos);
			break;
		case 11:
			LN(pos);
			break;
		case 12:
			LOG2(pos);
			break;
		case 13:
			LOG10(pos);
			break;
		case 14:
			RAD(pos);
			break;
		case 15:
			EXP(pos);
			break;
		case 16:
			SQRT(pos);
			break;
		case 17:
			SINH(pos);
			break;
		case 18:
			COSH(pos);
			break;
		case 19:
			TANH(pos);
			break;
		case 20:
			COTH(pos);
			break;
		case 21:
			SECH(pos);
			break;
		case 22:
			CSCH(pos);
			break;
		case 23:
			DEG(pos);
			break;
		case 24:
			ABS(pos);
			break;
		case 25:
			SGN(pos);
			break;
		case 26:
			FLOOR(pos);
			break;
		case 27:
			CEIL(pos);
			break;
		case 29:
			NOT(pos);
			break;
		case 30:
			ARSINH(pos);
			break;
		case 31:
			ARCOSH(pos);
			break;
		case 32:
			ARTANH(pos);
			break;
		case 33:
			ARCOTH(pos);
			break;
		case 34:
			ARSECH(pos);
			break;
		case 35:
			ARCSCH(pos);
			break;
		case 36:
			SA(pos);
			break;
		case 37:
			SINC(pos);
			break;
		case 38:
			BELL_NUMBER(pos);
			break;
		case 39:
			LUCAS_NUMBER(pos);
			break;
		case 40:
			FIBONACCI_NUMBER(pos);
			break;
		case 41:
			HARMONIC_NUMBER(pos);
			break;
		case 42:
			IS_PRIME(pos);
			break;
		case 43:
			PRIME_COUNT(pos);
			break;
		case 44:
			EXP_INT(pos);
			break;
		case 45:
			LOG_INT(pos);
			break;
		case 46:
			OFF_LOG_INT(pos);
			break;
		case 47:
			GAUSS_ERF(pos);
			break;
		case 48:
			GAUSS_ERFC(pos);
			break;
		case 49:
			GAUSS_ERF_INV(pos);
			break;
		case 50:
			GAUSS_ERFC_INV(pos);
			break;
		case 51:
			ULP(pos);
			break;
		case 52:
			ISNAN(pos);
			break;
		case 53:
			NDIG10(pos);
			break;
		case 54:
			NFACT(pos);
			break;
		case 55:
			ARCSEC(pos);
			break;
		case 56:
			ARCCSC(pos);
			break;
		case 57:
			GAMMA(pos);
			break;
		case 58:
			LAMBERT_W0(pos);
			break;
		case 59:
			LAMBERT_W1(pos);
			break;
		case 60:
			SGN_GAMMA(pos);
			break;
		case 61:
			LOG_GAMMA(pos);
			break;
		case 62:
			DI_GAMMA(pos);
			break;
		case 63:
			UDF_PARAM(pos);
			break;
		case 28:
			break;
		}
	}

	private void f2ArgCalc(int pos)
	{
		switch (tokensList[pos].tokenId)
		{
		case 1:
			LOG(pos);
			break;
		case 2:
			MOD(pos);
			break;
		case 3:
			BINOM_COEFF(pos);
			break;
		case 4:
			BERNOULLI_NUMBER(pos);
			break;
		case 5:
			STIRLING1_NUMBER(pos);
			break;
		case 6:
			STIRLING2_NUMBER(pos);
			break;
		case 7:
			WORPITZKY_NUMBER(pos);
			break;
		case 8:
			EULER_NUMBER(pos);
			break;
		case 9:
			KRONECKER_DELTA(pos);
			break;
		case 10:
			EULER_POLYNOMIAL(pos);
			break;
		case 11:
			HARMONIC2_NUMBER(pos);
			break;
		case 12:
			RND_VAR_UNIFORM_CONT(pos);
			break;
		case 13:
			RND_VAR_UNIFORM_DISCR(pos);
			break;
		case 14:
			ROUND(pos);
			break;
		case 15:
			RND_NORMAL(pos);
			break;
		case 16:
			NDIG(pos);
			break;
		case 17:
			DIGIT10(pos);
			break;
		case 18:
			FACTVAL(pos);
			break;
		case 19:
			FACTEXP(pos);
			break;
		case 20:
			ROOT(pos);
			break;
		case 21:
			INC_GAMMA_LOWER(pos);
			break;
		case 22:
			INC_GAMMA_UPPER(pos);
			break;
		case 23:
			REG_GAMMA_LOWER(pos);
			break;
		case 24:
			REG_GAMMA_UPPER(pos);
			break;
		case 25:
			PERMUTATIONS(pos);
			break;
		case 26:
			BETA(pos);
			break;
		case 27:
			LOG_BETA(pos);
			break;
		}
	}

	private void f3ArgCalc(int pos)
	{
		switch (tokensList[pos].tokenId)
		{
		case 2:
			IF(pos);
			break;
		case 3:
			CHI(pos);
			break;
		case 4:
			CHI_LR(pos);
			break;
		case 5:
			CHI_L(pos);
			break;
		case 6:
			CHI_R(pos);
			break;
		case 7:
			PDF_UNIFORM_CONT(pos);
			break;
		case 8:
			CDF_UNIFORM_CONT(pos);
			break;
		case 9:
			QNT_UNIFORM_CONT(pos);
			break;
		case 10:
			PDF_NORMAL(pos);
			break;
		case 11:
			CDF_NORMAL(pos);
			break;
		case 12:
			QNT_NORMAL(pos);
			break;
		case 13:
			DIGIT(pos);
			break;
		case 14:
			INC_BETA(pos);
			break;
		case 15:
			REG_BETA(pos);
			break;
		}
	}

	private void variadicFunCalc(int pos)
	{
		switch (tokensList[pos].tokenId)
		{
		case 1:
			IFF(pos);
			break;
		case 2:
			MIN_VARIADIC(pos);
			break;
		case 3:
			MAX_VARIADIC(pos);
			break;
		case 8:
			SUM_VARIADIC(pos);
			break;
		case 9:
			PROD_VARIADIC(pos);
			break;
		case 10:
			AVG_VARIADIC(pos);
			break;
		case 11:
			VAR_VARIADIC(pos);
			break;
		case 12:
			STD_VARIADIC(pos);
			break;
		case 4:
			CONTINUED_FRACTION(pos);
			break;
		case 5:
			CONTINUED_POLYNOMIAL(pos);
			break;
		case 6:
			GCD(pos);
			break;
		case 7:
			LCM(pos);
			break;
		case 13:
			RND_LIST(pos);
			break;
		case 14:
			COALESCE(pos);
			break;
		case 15:
			OR_VARIADIC(pos);
			break;
		case 16:
			AND_VARIADIC(pos);
			break;
		case 17:
			XOR_VARIADIC(pos);
			break;
		case 18:
			ARGMIN_VARIADIC(pos);
			break;
		case 19:
			ARGMAX_VARIADIC(pos);
			break;
		case 20:
			MEDIAN_VARIADIC(pos);
			break;
		case 21:
			MODE_VARIADIC(pos);
			break;
		case 22:
			BASE_VARIADIC(pos);
			break;
		case 23:
			NDIST_VARIADIC(pos);
			break;
		}
	}

	private void calculusCalc(int pos)
	{
		switch (tokensList[pos].tokenId)
		{
		case 1:
			SUM(pos);
			break;
		case 3:
			PROD(pos);
			break;
		case 15:
			MIN(pos);
			break;
		case 16:
			MAX(pos);
			break;
		case 12:
			AVG(pos);
			break;
		case 13:
			VAR(pos);
			break;
		case 14:
			STD(pos);
			break;
		case 5:
			INTEGRAL(pos);
			break;
		case 17:
			SOLVE(pos);
			break;
		case 6:
			DERIVATIVE(pos, 3);
			break;
		case 7:
			DERIVATIVE(pos, 1);
			break;
		case 8:
			DERIVATIVE(pos, 2);
			break;
		case 9:
			DERIVATIVE_NTH(pos, 3);
			break;
		case 10:
			FORWARD_DIFFERENCE(pos);
			break;
		case 11:
			BACKWARD_DIFFERENCE(pos);
			break;
		case 2:
		case 4:
			break;
		}
	}

	private void bolCalc(int pos)
	{
		switch (tokensList[pos].tokenId)
		{
		case 1:
			AND(pos);
			break;
		case 7:
			CIMP(pos);
			break;
		case 9:
			CNIMP(pos);
			break;
		case 10:
			EQV(pos);
			break;
		case 6:
			IMP(pos);
			break;
		case 2:
			NAND(pos);
			break;
		case 8:
			NIMP(pos);
			break;
		case 4:
			NOR(pos);
			break;
		case 3:
			OR(pos);
			break;
		case 5:
			XOR(pos);
			break;
		}
	}

	private void bitwiseCalc(int pos)
	{
		switch (tokensList[pos].tokenId)
		{
		case 2:
			BITWISE_AND(pos);
			break;
		case 4:
			BITWISE_OR(pos);
			break;
		case 3:
			BITWISE_XOR(pos);
			break;
		case 5:
			BITWISE_LEFT_SHIFT(pos);
			break;
		case 6:
			BITWISE_RIGHT_SHIFT(pos);
			break;
		}
	}

	private void addUDFSpecificParserKeyWords()
	{
		addKeyWord("par", "Automatically generated function for user defined functions, returns function parameter value at index 'i'", 63, "par(i)", "4.2", 4);
		addKeyWord("[npar]", "Automatically generated constant for user defined functions, returns number of given function parameters", 303, "[npar]", "4.2", 9);
	}

	private void addParserKeyWords()
	{
		addKeyWord("+", "Addition", 1, "a + b", "1.0", 1);
		addKeyWord("-", "Subtraction", 2, "a - b", "1.0", 1);
		addKeyWord("*", "Nultiplication", 3, "a * b", "1.0", 1);
		addKeyWord("/", "Division", 4, "a / b", "1.0", 1);
		addKeyWord("^", "Exponentiation", 5, "a^b", "1.0", 1);
		addKeyWord("!", "Factorial", 6, "n!", "1.0", 1);
		addKeyWord("#", "Modulo function", 7, "a # b", "1.0", 1);
		addKeyWord("%", "Percentage", 8, "n%", "4.1", 1);
		addKeyWord("^^", "Tetration (hyper-4, power tower, exponential tower)", 9, "a^^n", "4.2", 1);
		addKeyWord("~", "Negation", 11, "~p", "1.0", 2);
		addKeyWord("&", "Logical conjunction (AND)", 1, "p & q", "1.0", 2);
		addKeyWord("&&", "Logical conjunction (AND)", 1, "p && q", "1.0", 2);
		addKeyWord("/\\", "Logical conjunction (AND)", 1, "p /\\ q", "1.0", 2);
		addKeyWord("~&", "NAND - Sheffer stroke", 2, "p ~& q", "1.0", 2);
		addKeyWord("~&&", "NAND - Sheffer stroke", 2, "p ~&& q", "1.0", 2);
		addKeyWord("~/\\", "NAND - Sheffer stroke", 2, "p ~/\\ q", "1.0", 2);
		addKeyWord("|", "Logical disjunction (OR)", 3, "p | q", "1.0", 2);
		addKeyWord("||", "Logical disjunction (OR)", 3, "p || q", "1.0", 2);
		addKeyWord("\\/", "Logical disjunction (OR)", 3, "p \\/ q", "1.0", 2);
		addKeyWord("~|", "Logical NOR", 4, "p ~| q", "1.0", 2);
		addKeyWord("~||", "Logical NOR", 4, "p ~|| q", "1.0", 2);
		addKeyWord("~\\/", "Logical NOR", 4, "p ~\\/ q", "1.0", 2);
		addKeyWord("(+)", "Exclusive or (XOR)", 5, "p (+) q", "1.0", 2);
		addKeyWord("-->", "Implication (IMP)", 6, "p --> q", "1.0", 2);
		addKeyWord("-/>", "Material nonimplication (NIMP)", 8, "p  -/> q", "1.0", 2);
		addKeyWord("<--", "Converse implication (CIMP)", 7, "p <-- q", "1.0", 2);
		addKeyWord("</-", "Converse nonimplication (CNIMP)", 9, "p </- q", "1.0", 2);
		addKeyWord("<->", "Logical biconditional (EQV)", 10, "p <-> q", "1.0", 2);
		addKeyWord("=", "Equality", 1, "a = b", "1.0", 3);
		addKeyWord("==", "Equality", 1, "a == b", "1.0", 3);
		addKeyWord("<>", "Inequation", 2, "a <> b", "1.0", 3);
		addKeyWord("~=", "Inequation", 2, "a ~= b", "1.0", 3);
		addKeyWord("!=", "Inequation", 2, "a != b", "1.0", 3);
		addKeyWord("<", "Lower than", 3, "a < b", "1.0", 3);
		addKeyWord(">", "Greater than", 4, "a > b", "1.0", 3);
		addKeyWord("<=", "Lower or equal", 5, "a <= b", "1.0", 3);
		addKeyWord(">=", "Greater or equal", 6, "a >= b", "1.0", 3);
		if (!parserKeyWordsOnly)
		{
			addKeyWord("sin", "Trigonometric sine function", 1, "sin(x)", "1.0", 4);
			addKeyWord("cos", "Trigonometric cosine function", 2, "cos(x)", "1.0", 4);
			addKeyWord("tan", "Trigonometric tangent function", 3, "tan(x)", "1.0", 4);
			addKeyWord("tg", "Trigonometric tangent function", 3, "tg(x)", "1.0", 4);
			addKeyWord("ctan", "Trigonometric cotangent function", 4, "ctan(x)", "1.0", 4);
			addKeyWord("ctg", "Trigonometric cotangent function", 4, "ctg(x)", "1.0", 4);
			addKeyWord("cot", "Trigonometric cotangent function", 4, "cot(x)", "1.0", 4);
			addKeyWord("sec", "Trigonometric secant function", 5, "sec(x)", "1.0", 4);
			addKeyWord("cosec", "Trigonometric cosecant function", 6, "cosec(x)", "1.0", 4);
			addKeyWord("csc", "Trigonometric cosecant function", 6, "csc(x)", "1.0", 4);
			addKeyWord("asin", "Inverse trigonometric sine function", 7, "asin(x)", "1.0", 4);
			addKeyWord("arsin", "Inverse trigonometric sine function", 7, "arsin(x)", "1.0", 4);
			addKeyWord("arcsin", "Inverse trigonometric sine function", 7, "arcsin(x)", "1.0", 4);
			addKeyWord("acos", "Inverse trigonometric cosine function", 8, "acos(x)", "1.0", 4);
			addKeyWord("arcos", "Inverse trigonometric cosine function", 8, "arcos(x)", "1.0", 4);
			addKeyWord("arccos", "Inverse trigonometric cosine function", 8, "arccos(x)", "1.0", 4);
			addKeyWord("atan", "Inverse trigonometric tangent function", 9, "atan(x)", "1.0", 4);
			addKeyWord("arctan", "Inverse trigonometric tangent function", 9, "arctan(x)", "1.0", 4);
			addKeyWord("atg", "Inverse trigonometric tangent function", 9, "atg(x)", "1.0", 4);
			addKeyWord("arctg", "Inverse trigonometric tangent function", 9, "arctg(x)", "1.0", 4);
			addKeyWord("actan", "Inverse trigonometric cotangent function", 10, "actan(x)", "1.0", 4);
			addKeyWord("arcctan", "Inverse trigonometric cotangent function", 10, "arcctan(x)", "1.0", 4);
			addKeyWord("actg", "Inverse trigonometric cotangent function", 10, "actg(x)", "1.0", 4);
			addKeyWord("arcctg", "Inverse trigonometric cotangent function", 10, "arcctg(x)", "1.0", 4);
			addKeyWord("acot", "Inverse trigonometric cotangent function", 10, "acot(x)", "1.0", 4);
			addKeyWord("arccot", "Inverse trigonometric cotangent function", 10, "arccot(x)", "1.0", 4);
			addKeyWord("ln", "Natural logarithm function (base e)", 11, "ln(x)", "1.0", 4);
			addKeyWord("log2", "Binary logarithm function (base 2)", 12, "log2(x)", "1.0", 4);
			addKeyWord("log10", "Common logarithm function (base 10)", 13, "log10(x)", "1.0", 4);
			addKeyWord("rad", "Degrees to radians function", 14, "rad(x)", "1.0", 4);
			addKeyWord("exp", "Exponential function", 15, "exp(x)", "1.0", 4);
			addKeyWord("sqrt", "Squre root function", 16, "sqrt(x)", "1.0", 4);
			addKeyWord("sinh", "Hyperbolic sine function", 17, "sinh(x)", "1.0", 4);
			addKeyWord("cosh", "Hyperbolic cosine function", 18, "cosh(x)", "1.0", 4);
			addKeyWord("tanh", "Hyperbolic tangent function", 19, "tanh(x)", "1.0", 4);
			addKeyWord("tgh", "Hyperbolic tangent function", 19, "tgh(x)", "1.0", 4);
			addKeyWord("ctanh", "Hyperbolic cotangent function", 20, "ctanh(x)", "1.0", 4);
			addKeyWord("coth", "Hyperbolic cotangent function", 20, "coth(x)", "1.0", 4);
			addKeyWord("ctgh", "Hyperbolic cotangent function", 20, "ctgh(x)", "1.0", 4);
			addKeyWord("sech", "Hyperbolic secant function", 21, "sech(x)", "1.0", 4);
			addKeyWord("csch", "Hyperbolic cosecant function", 22, "csch(x)", "1.0", 4);
			addKeyWord("cosech", "Hyperbolic cosecant function", 22, "cosech(x)", "1.0", 4);
			addKeyWord("deg", "Radians to degrees function", 23, "deg(x)", "1.0", 4);
			addKeyWord("abs", "Absolut value function", 24, "abs(x)", "1.0", 4);
			addKeyWord("sgn", "Signum function", 25, "sgn(x)", "1.0", 4);
			addKeyWord("floor", "Floor function", 26, "floor(x)", "1.0", 4);
			addKeyWord("ceil", "Ceiling function", 27, "ceil(x)", "1.0", 4);
			addKeyWord("not", "Negation function", 29, "not(x)", "1.0", 4);
			addKeyWord("asinh", "Inverse hyperbolic sine function", 30, "asinh(x)", "1.0", 4);
			addKeyWord("arsinh", "Inverse hyperbolic sine function", 30, "arsinh(x)", "1.0", 4);
			addKeyWord("arcsinh", "Inverse hyperbolic sine function", 30, "arcsinh(x)", "1.0", 4);
			addKeyWord("acosh", "Inverse hyperbolic cosine function", 31, "acosh(x)", "1.0", 4);
			addKeyWord("arcosh", "Inverse hyperbolic cosine function", 31, "arcosh(x)", "1.0", 4);
			addKeyWord("arccosh", "Inverse hyperbolic cosine function", 31, "arccosh(x)", "1.0", 4);
			addKeyWord("atanh", "Inverse hyperbolic tangent function", 32, "atanh(x)", "1.0", 4);
			addKeyWord("arctanh", "Inverse hyperbolic tangent function", 32, "arctanh(x)", "1.0", 4);
			addKeyWord("atgh", "Inverse hyperbolic tangent function", 32, "atgh(x)", "1.0", 4);
			addKeyWord("arctgh", "Inverse hyperbolic tangent function", 32, "arctgh(x)", "1.0", 4);
			addKeyWord("actanh", "Inverse hyperbolic cotangent function", 33, "actanh(x)", "1.0", 4);
			addKeyWord("arcctanh", "Inverse hyperbolic cotangent function", 33, "arcctanh(x)", "1.0", 4);
			addKeyWord("acoth", "Inverse hyperbolic cotangent function", 33, "acoth(x)", "1.0", 4);
			addKeyWord("arcoth", "Inverse hyperbolic cotangent function", 33, "arcoth(x)", "1.0", 4);
			addKeyWord("arccoth", "Inverse hyperbolic cotangent function", 33, "arccoth(x)", "1.0", 4);
			addKeyWord("actgh", "Inverse hyperbolic cotangent function", 33, "actgh(x)", "1.0", 4);
			addKeyWord("arcctgh", "Inverse hyperbolic cotangent function", 33, "arcctgh(x)", "1.0", 4);
			addKeyWord("asech", "Inverse hyperbolic secant function", 34, "asech(x)", "1.0", 4);
			addKeyWord("arsech", "Inverse hyperbolic secant function", 34, "arsech(x)", "1.0", 4);
			addKeyWord("arcsech", "Inverse hyperbolic secant function", 34, "arcsech(x)", "1.0", 4);
			addKeyWord("acsch", "Inverse hyperbolic cosecant function", 35, "acsch(x)", "1.0", 4);
			addKeyWord("arcsch", "Inverse hyperbolic cosecant function", 35, "arcsch(x)", "1.0", 4);
			addKeyWord("arccsch", "Inverse hyperbolic cosecant function", 35, "arccsch(x)", "1.0", 4);
			addKeyWord("acosech", "Inverse hyperbolic cosecant function", 35, "acosech(x)", "1.0", 4);
			addKeyWord("arcosech", "Inverse hyperbolic cosecant function", 35, "arcosech(x)", "1.0", 4);
			addKeyWord("arccosech", "Inverse hyperbolic cosecant function", 35, "arccosech(x)", "1.0", 4);
			addKeyWord("sinc", "Sinc function (normalized)", 36, "sinc(x)", "1.0", 4);
			addKeyWord("Sa", "Sinc function (normalized)", 36, "Sa(x)", "1.0", 4);
			addKeyWord("Sinc", "Sinc function (unnormalized)", 37, "Sinc(x)", "1.0", 4);
			addKeyWord("Bell", "Bell number", 38, "Bell(n)", "1.0", 4);
			addKeyWord("Fib", "Fibonacci number", 40, "Fib(n)", "1.0", 4);
			addKeyWord("Luc", "Lucas number", 39, "Luc(n)", "1.0", 4);
			addKeyWord("harm", "Harmonic number", 41, "harm(n)", "1.0", 4);
			addKeyWord("ispr", "Prime number test (is number a prime?)", 42, "ispr(n)", "2.3", 4);
			addKeyWord("Pi", "Prime-counting function - Pi(x)", 43, "Pi(n)", "2.3", 4);
			addKeyWord("Ei", "Exponential integral function (non-elementary special function) - usage example: Ei(x)", 44, "Ei(x)", "2.3", 4);
			addKeyWord("li", "Logarithmic integral function (non-elementary special function) - usage example: li(x)", 45, "li(x)", "2.3", 4);
			addKeyWord("Li", "Offset logarithmic integral function (non-elementary special function) - usage example: Li(x)", 46, "Li(x)", "2.3", 4);
			addKeyWord("erf", "Gauss error function (non-elementary special function) - usage example: 2 + erf(x)", 47, "erf(x)", "3.0", 4);
			addKeyWord("erfc", "Gauss complementary error function (non-elementary special function) - usage example: 1 - erfc(x)", 48, "erfc(x)", "3.0", 4);
			addKeyWord("erfInv", "Inverse Gauss error function (non-elementary special function) - usage example: erfInv(x)", 49, "erfInv(x)", "3.0", 4);
			addKeyWord("erfcInv", "Inverse Gauss complementary error function (non-elementary special function) - usage example: erfcInv(x)", 50, "erfcInv(x)", "3.0", 4);
			addKeyWord("ulp", "Unit in The Last Place - ulp(0.1)", 51, "ulp(x)", "3.0", 4);
			addKeyWord("isNaN", "Returns true = 1 if value is a Not-a-Number (NaN), false = 0 otherwise - usage example: isNaN(x)", 52, "isNaN(x)", "4.1", 4);
			addKeyWord("ndig10", "Number of digits in numeral system with base 10", 53, "ndig10(x)", "4.1", 4);
			addKeyWord("nfact", "Prime decomposition - number of distinct prime factors", 54, "nfact(x)", "4.1", 4);
			addKeyWord("arcsec", "Inverse trigonometric secant", 55, "arcsec(x)", "4.1", 4);
			addKeyWord("arccsc", "Inverse trigonometric cosecant", 56, "arccsc(x)", "4.1", 4);
			addKeyWord("Gamma", "Gamma special function Γ(s)", 57, "Gamma(x)", "4.2", 4);
			addKeyWord("LambW0", "Lambert-W special function, principal branch 0, also called the omega function or product logarithm", 58, "LambW0(x)", "4.2", 4);
			addKeyWord("LambW1", "Lambert-W special function, branch -1, also called the omega function or product logarithm", 59, "LambW1(x)", "4.2", 4);
			addKeyWord("sgnGamma", "Signum of Gamma special function, Γ(s)", 60, "sgnGamma(x)", "4.2", 4);
			addKeyWord("logGamma", "Log Gamma special function, lnΓ(s)", 61, "logGamma(x)", "4.2", 4);
			addKeyWord("diGamma", "Digamma function as the logarithmic derivative of the Gamma special function, ψ(x)", 62, "diGamma(x)", "4.2", 4);
			addKeyWord("log", "Logarithm function", 1, "log(a, b)", "1.0", 5);
			addKeyWord("mod", "Modulo function", 2, "mod(a, b)", "1.0", 5);
			addKeyWord("C", "Binomial coefficient function, number of k-combinations that can be drawn from n-elements set", 3, "C(n, k)", "1.0", 5);
			addKeyWord("nCk", "Binomial coefficient function, number of k-combinations that can be drawn from n-elements set", 3, "nCk(n,k)", "4.2", 5);
			addKeyWord("Bern", "Bernoulli numbers", 4, "Bern(m, n)", "1.0", 5);
			addKeyWord("Stirl1", "Stirling numbers of the first kind", 5, "Stirl1(n, k)", "1.0", 5);
			addKeyWord("Stirl2", "Stirling numbers of the second kind", 6, "Stirl2(n, k)", "1.0", 5);
			addKeyWord("Worp", "Worpitzky number", 7, "Worp(n, k)", "1.0", 5);
			addKeyWord("Euler", "Euler number", 8, "Euler(n, k)", "1.0", 5);
			addKeyWord("KDelta", "Kronecker delta", 9, "KDelta(i, j)", "1.0", 5);
			addKeyWord("EulerPol", "EulerPol", 10, "EulerPol", "1.0", 5);
			addKeyWord("Harm", "Harmonic number", 11, "Harm(x, n)", "1.0", 5);
			addKeyWord("rUni", "Random variable - Uniform continuous distribution U(a,b), usage example: 2*rUni(2,10)", 12, "rUni(a, b)", "3.0", 5);
			addKeyWord("rUnid", "Random variable - Uniform discrete distribution U{a,b}, usage example: 2*rUnid(2,100)", 13, "rUnid(a, b)", "3.0", 5);
			addKeyWord("round", "Half-up rounding, usage examples: round(2.2, 0) = 2, round(2.6, 0) = 3, round(2.66,1) = 2.7", 14, "round(x, n)", "3.0", 5);
			addKeyWord("rNor", "Random variable - Normal distribution N(m,s) m - mean, s - stddev, usage example: 3*rNor(0,1)", 15, "rNor(mean, stdv)", "3.0", 5);
			addKeyWord("ndig", "Number of digits representing the number in numeral system with given base", 16, "ndig(number, base)", "4.1", 5);
			addKeyWord("dig10", "Digit at position 1 ... n (left -> right) or 0 ... -(n-1) (right -> left) - base 10 numeral system", 17, "dig10(num, pos)", "4.1", 5);
			addKeyWord("factval", "Prime decomposition - factor value at position between 1 ... nfact(n) - ascending order by factor value", 18, "factval(number, factorid)", "4.1", 5);
			addKeyWord("factexp", "Prime decomposition - factor exponent / multiplicity at position between 1 ... nfact(n) - ascending order by factor value", 19, "factexp(number, factorid)", "4.1", 5);
			addKeyWord("root", "N-th order root of a number", 20, "root(rootorder, number)", "4.1", 5);
			addKeyWord("GammaL", "Lower incomplete gamma special function", 21, "GammaL(s,x)", "4.2", 5);
			addKeyWord("GammaU", "Upper incomplete Gamma special function", 22, "GammaU(s,x)", "4.2", 5);
			addKeyWord("GammaRegL", "Lower regularized P gamma special function", 23, "GammaRegL(s,x)", "4.2", 5);
			addKeyWord("GammaRegU", "Upper regularized Q Gamma special function", 24, "GammaRegU(s,x)", "4.2", 5);
			addKeyWord("GammaP", "Lower regularized P gamma special function", 23, "GammaP(s,x)", "4.2", 5);
			addKeyWord("GammaQ", "Upper regularized Q Gamma special function", 24, "GammaQ(s,x)", "4.2", 5);
			addKeyWord("nPk", "Number of k-permutations that can be drawn from n-elements set", 25, "nPk(n,k)", "4.2", 5);
			addKeyWord("Beta", "The Beta special function B(x,y), also called the Euler integral of the first kind", 26, "Beta(x,y)", "4.2", 5);
			addKeyWord("logBeta", "The Log Beta special function ln B(x,y), also called the Log Euler integral of the first kind, ln B(x,y)", 27, "logBeta(x,y)", "4.2", 5);
			addKeyWord("if", "If function", 1, "if( cond, expr-if-true, expr-if-false )", "1.0", 6);
			addKeyWord("chi", "Characteristic function for x in (a,b)", 3, "chi(x, a, b)", "1.0", 6);
			addKeyWord("CHi", "Characteristic function for x in [a,b]", 4, "CHi(x, a, b)", "1.0", 6);
			addKeyWord("Chi", "Characteristic function for x in [a,b)", 5, "Chi(x, a, b)", "1.0", 6);
			addKeyWord("cHi", "Characteristic function for x in (a,b]", 6, "cHi(x, a, b)", "1.0", 6);
			addKeyWord("pUni", "Probability distribution function - Uniform continuous distribution U(a,b)", 7, "pUni(x, a, b)", "3.0", 6);
			addKeyWord("cUni", "Cumulative distribution function - Uniform continuous distribution U(a,b)", 8, "cUni(x, a, b)", "3.0", 6);
			addKeyWord("qUni", "Quantile function (inverse cumulative distribution function) - Uniform continuous distribution U(a,b)", 9, "qUni(q, a, b)", "3.0", 6);
			addKeyWord("pNor", "Probability distribution function - Normal distribution N(m,s)", 10, "pNor(x, mean, stdv)", "3.0", 6);
			addKeyWord("cNor", "Cumulative distribution function - Normal distribution N(m,s)", 11, "cNor(x, mean, stdv)", "3.0", 6);
			addKeyWord("qNor", "Quantile function (inverse cumulative distribution function)", 12, "qNor(q, mean, stdv)", "3.0", 6);
			addKeyWord("dig", "Digit at position 1 ... n (left -> right) or 0 ... -(n-1) (right -> left) - numeral system with given base", 13, "dig(num, pos, base)", "4.1", 6);
			addKeyWord("BetaInc", "The incomplete beta special function B(x; a, b), also called the incomplete Euler integral of the first kind", 14, "BetaInc(x,a,b)", "4.2", 6);
			addKeyWord("BetaReg", "The regularized incomplete beta (or regularized beta) special function I(x; a, b), also called the regularized incomplete Euler integral of the first kind", 15, "BetaReg(x,a,b)", "4.2", 6);
			addKeyWord("BetaI", "The regularized incomplete beta (or regularized beta) special function I(x; a, b), also called the regularized incomplete Euler integral of the first kind", 15, "BetaI(x,a,b)", "4.2", 6);
			addKeyWord("iff", "If function", 1, "iff( cond-1, expr-1; ... ; cond-n, expr-n )", "1.0", 7);
			addKeyWord("min", "Minimum function", 2, "min(a1, ..., an)", "1.0", 7);
			addKeyWord("max", "Maximum function", 3, "max(a1, ..., an)", "1.0", 7);
			addKeyWord("ConFrac", "Continued fraction", 4, "ConFrac(a1, ..., an)", "1.0", 7);
			addKeyWord("ConPol", "Continued polynomial", 5, "ConPol(a1, ..., an)", "1.0", 7);
			addKeyWord("gcd", "Greatest common divisor", 6, "gcd(a1, ..., an)", "1.0", 7);
			addKeyWord("lcm", "Least common multiple", 7, "lcm(a1, ..., an)", "1.0", 7);
			addKeyWord("add", "Summation operator", 8, "add(a1, ..., an)", "2.4", 7);
			addKeyWord("multi", "Multiplication", 9, "multi(a1, ..., an)", "2.4", 7);
			addKeyWord("mean", "Mean / average value", 10, "mean(a1, ..., an)", "2.4", 7);
			addKeyWord("var", "Bias-corrected sample variance", 11, "var(a1, ..., an)", "2.4", 7);
			addKeyWord("std", "Bias-corrected sample standard deviation", 12, "std(a1, ..., an)", "2.4", 7);
			addKeyWord("rList", "Random number from given list of numbers", 13, "rList(a1, ..., an)", "3.0", 7);
			addKeyWord("coalesce", "Returns the first non-NaN value", 14, "coalesce(a1, ..., an)", "4.1", 7);
			addKeyWord("or", "Logical disjunction (OR) - variadic", 15, "or(a1, ..., an)", "4.1", 7);
			addKeyWord("and", "Logical conjunction (AND) - variadic", 16, "and(a1, ..., an)", "4.1", 7);
			addKeyWord("xor", "Exclusive or (XOR) - variadic", 17, "xor(a1, ..., an)", "4.1", 7);
			addKeyWord("argmin", "Arguments / indices of the minima", 18, "argmin(a1, ..., an)", "4.1", 7);
			addKeyWord("argmax", "Arguments / indices of the maxima", 19, "argmax(a1, ..., an)", "4.1", 7);
			addKeyWord("med", "The sample median", 20, "med(a1, ..., an)", "4.1", 7);
			addKeyWord("mode", "Mode - the value that appears most often", 21, "mode(a1, ..., an)", "4.1", 7);
			addKeyWord("base", "Returns number in given numeral system base represented by list of digits", 22, "base(b, d1, ..., dn)", "4.1", 7);
			addKeyWord("ndist", "Number of distinct values", 23, "ndist(v1, ..., vn)", "4.1", 7);
			addKeyWord("sum", "Summation operator - SIGMA", 1, "sum( i, from, to, expr , <by> )", "1.0", 8);
			addKeyWord("prod", "Product operator - PI", 3, "prod( i, from, to, expr , <by> )", "1.0", 8);
			addKeyWord("int", "Definite integral operator", 5, "int( expr, arg, from, to )", "1.0", 8);
			addKeyWord("der", "Derivative operator", 6, "der( expr, arg, <point> )", "1.0", 8);
			addKeyWord("der-", "Left derivative operator", 7, "der-( expr, arg, <point> )", "1.0", 8);
			addKeyWord("der+", "Right derivative operator", 8, "der+( expr, arg, <point> )", "1.0", 8);
			addKeyWord("dern", "n-th derivative operator", 9, "dern( expr, n, arg )", "1.0", 8);
			addKeyWord("diff", "Forward difference operator", 10, "diff( expr, arg, <delta> )", "1.0", 8);
			addKeyWord("difb", "Backward difference operator", 11, "difb( expr, arg, <delta> )", "1.0", 8);
			addKeyWord("avg", "Average operator", 12, "avg( i, from, to, expr , <by> )", "2.4", 8);
			addKeyWord("vari", "Bias-corrected sample variance operator", 13, "vari( i, from, to, expr , <by> )", "2.4", 8);
			addKeyWord("stdi", "Bias-corrected sample standard deviation operator", 14, "stdi( i, from, to, expr , <by> )", "2.4", 8);
			addKeyWord("mini", "Minimum value", 15, "mini( i, from, to, expr , <by> )", "2.4", 8);
			addKeyWord("maxi", "Maximum value", 16, "maxi( i, from, to, expr , <by> )", "2.4", 8);
			addKeyWord("solve", "f(x) = 0 equation solving, function root finding", 17, "solve( expr, arg, from, to )", "4.0", 8);
			addKeyWord("pi", "Pi, Archimedes' constant or Ludolph's number", 1, "pi", "1.0", 9);
			addKeyWord("e", "Napier's constant, or Euler's number, base of Natural logarithm", 2, "e", "1.0", 9);
			addKeyWord("[gam]", "Euler-Mascheroni constant", 3, "[gam]", "1.0", 9);
			addKeyWord("[phi]", "Golden ratio", 4, "[phi]", "1.0", 9);
			addKeyWord("[PN]", "Plastic constant", 5, "[PN]", "1.0", 9);
			addKeyWord("[B*]", "Embree-Trefethen constant", 6, "[B*]", "1.0", 9);
			addKeyWord("[F'd]", "Feigenbaum constant alfa", 7, "[F'd]", "1.0", 9);
			addKeyWord("[F'a]", "Feigenbaum constant delta", 8, "[F'a]", "1.0", 9);
			addKeyWord("[C2]", "Twin prime constant", 9, "[C2]", "1.0", 9);
			addKeyWord("[M1]", "Meissel-Mertens constant", 10, "[M1]", "1.0", 9);
			addKeyWord("[B2]", "Brun's constant for twin primes", 11, "[B2]", "1.0", 9);
			addKeyWord("[B4]", "Brun's constant for prime quadruplets", 12, "[B4]", "1.0", 9);
			addKeyWord("[BN'L]", "de Bruijn-Newman constant", 13, "[BN'L]", "1.0", 9);
			addKeyWord("[Kat]", "Catalan's constant", 14, "[Kat]", "1.0", 9);
			addKeyWord("[K*]", "Landau-Ramanujan constant", 15, "[K*]", "1.0", 9);
			addKeyWord("[K.]", "Viswanath's constant", 16, "[K.]", "1.0", 9);
			addKeyWord("[B'L]", "Legendre's constant", 17, "[B'L]", "1.0", 9);
			addKeyWord("[RS'm]", "Ramanujan-Soldner constant", 18, "[RS'm]", "1.0", 9);
			addKeyWord("[EB'e]", "Erdos-Borwein constant", 19, "[EB'e]", "1.0", 9);
			addKeyWord("[Bern]", "Bernstein's constant", 20, "[Bern]", "1.0", 9);
			addKeyWord("[GKW'l]", "Gauss-Kuzmin-Wirsing constant", 21, "[GKW'l]", "1.0", 9);
			addKeyWord("[HSM's]", "Hafner-Sarnak-McCurley constant", 22, "[HSM's]", "1.0", 9);
			addKeyWord("[lm]", "Golomb-Dickman constant", 23, "[lm]", "1.0", 9);
			addKeyWord("[Cah]", "Cahen's constant", 24, "[Cah]", "1.0", 9);
			addKeyWord("[Ll]", "Laplace limit", 25, "[Ll]", "1.0", 9);
			addKeyWord("[AG]", "Alladi-Grinstead constant", 26, "[AG]", "1.0", 9);
			addKeyWord("[L*]", "Lengyel's constant", 27, "[L*]", "1.0", 9);
			addKeyWord("[L.]", "Levy's constant", 28, "[L.]", "1.0", 9);
			addKeyWord("[Dz3]", "Apery's constant", 29, "[Dz3]", "1.0", 9);
			addKeyWord("[A3n]", "Mills' constant", 30, "[A3n]", "1.0", 9);
			addKeyWord("[Bh]", "Backhouse's constant", 31, "[Bh]", "1.0", 9);
			addKeyWord("[Pt]", "Porter's constant", 32, "[Pt]", "1.0", 9);
			addKeyWord("[L2]", "Lieb's square ice constant", 33, "[L2]", "1.0", 9);
			addKeyWord("[Nv]", "Niven's constant", 34, "[Nv]", "1.0", 9);
			addKeyWord("[Ks]", "Sierpinski's constant", 35, "[Ks]", "1.0", 9);
			addKeyWord("[Kh]", "Khinchin's constant", 36, "[Kh]", "1.0", 9);
			addKeyWord("[FR]", "Fransen-Robinson constant", 37, "[FR]", "1.0", 9);
			addKeyWord("[La]", "Landau's constant", 38, "[La]", "1.0", 9);
			addKeyWord("[P2]", "Parabolic constant", 39, "[P2]", "1.0", 9);
			addKeyWord("[Om]", "Omega constant", 40, "[Om]", "1.0", 9);
			addKeyWord("[MRB]", "MRB constant", 41, "[MRB]", "1.0", 9);
			addKeyWord("[li2]", "li(2) - Logarithmic integral function at x=2", 42, "[li2]", "2.3", 9);
			addKeyWord("[EG]", "Gompertz constant", 43, "[EG]", "2.3", 9);
			addKeyWord("[c]", "<Physical Constant> Light speed in vacuum [m/s] (m=1, s=1)", 101, "[c]", "4.0", 9);
			addKeyWord("[G.]", "<Physical Constant> Gravitational constant (m=1, kg=1, s=1)]", 102, "[G.]", "4.0", 9);
			addKeyWord("[g]", "<Physical Constant> Gravitational acceleration on Earth [m/s^2] (m=1, s=1)", 103, "[g]", "4.0", 9);
			addKeyWord("[hP]", "<Physical Constant> Planck constant (m=1, kg=1, s=1)", 104, "[hP]", "4.0", 9);
			addKeyWord("[h-]", "<Physical Constant> Reduced Planck constant / Dirac constant (m=1, kg=1, s=1)]", 105, "[h-]", "4.0", 9);
			addKeyWord("[lP]", "<Physical Constant> Planck length [m] (m=1)", 106, "[lP]", "4.0", 9);
			addKeyWord("[mP]", "<Physical Constant> Planck mass [kg] (kg=1)", 107, "[mP]", "4.0", 9);
			addKeyWord("[tP]", "<Physical Constant> Planck time [s] (s=1)", 108, "[tP]", "4.0", 9);
			addKeyWord("[ly]", "<Astronomical Constant> Light year [m] (m=1)", 201, "[ly]", "4.0", 9);
			addKeyWord("[au]", "<Astronomical Constant> Astronomical unit [m] (m=1)", 202, "[au]", "4.0", 9);
			addKeyWord("[pc]", "<Astronomical Constant> Parsec [m] (m=1)", 203, "[pc]", "4.0", 9);
			addKeyWord("[kpc]", "<Astronomical Constant> Kiloparsec [m] (m=1)", 204, "[kpc]", "4.0", 9);
			addKeyWord("[Earth-R-eq]", "<Astronomical Constant> Earth equatorial radius [m] (m=1)", 205, "[Earth-R-eq]", "4.0", 9);
			addKeyWord("[Earth-R-po]", "<Astronomical Constant> Earth polar radius [m] (m=1)", 206, "[Earth-R-po]", "4.0", 9);
			addKeyWord("[Earth-R]", "<Astronomical Constant> Earth mean radius (m=1)", 207, "[Earth-R]", "4.0", 9);
			addKeyWord("[Earth-M]", "<Astronomical Constant> Earth mass [kg] (kg=1)", 208, "[Earth-M]", "4.0", 9);
			addKeyWord("[Earth-D]", "<Astronomical Constant> Earth-Sun distance - semi major axis [m] (m=1)", 209, "[Earth-D]", "4.0", 9);
			addKeyWord("[Moon-R]", "<Astronomical Constant> Moon mean radius [m] (m=1)", 210, "[Moon-R]", "4.0", 9);
			addKeyWord("[Moon-M]", "<Astronomical Constant> Moon mass [kg] (kg=1)", 211, "[Moon-M]", "4.0", 9);
			addKeyWord("[Moon-D]", "<Astronomical Constant> Moon-Earth distance - semi major axis [m] (m=1)", 212, "[Moon-D]", "4.0", 9);
			addKeyWord("[Solar-R]", "<Astronomical Constant> Solar mean radius [m] (m=1)", 213, "[Solar-R]", "4.0", 9);
			addKeyWord("[Solar-M]", "<Astronomical Constant> Solar mass [kg] (kg=1)", 214, "[Solar-M]", "4.0", 9);
			addKeyWord("[Mercury-R]", "<Astronomical Constant> Mercury mean radius [m] (m=1)", 215, "[Mercury-R]", "4.0", 9);
			addKeyWord("[Mercury-M]", "<Astronomical Constant> Mercury mass [kg] (kg=1)", 216, "[Mercury-M]", "4.0", 9);
			addKeyWord("[Mercury-D]", "<Astronomical Constant> Mercury-Sun distance - semi major axis [m] (m=1)", 217, "[Mercury-D]", "4.0", 9);
			addKeyWord("[Venus-R]", "<Astronomical Constant> Venus mean radius [m] (m=1)", 218, "[Venus-R]", "4.0", 9);
			addKeyWord("[Venus-M]", "<Astronomical Constant> Venus mass [kg] (kg=1)", 219, "[Venus-M]", "4.0", 9);
			addKeyWord("[Venus-D]", "<Astronomical Constant> Venus-Sun distance - semi major axis [m] (m=1)", 220, "[Venus-D]", "4.0", 9);
			addKeyWord("[Mars-R]", "<Astronomical Constant> Mars mean radius [m] (m=1)", 221, "[Mars-R]", "4.0", 9);
			addKeyWord("[Mars-M]", "<Astronomical Constant> Mars mass [kg] (kg=1)", 222, "[Mars-M]", "4.0", 9);
			addKeyWord("[Mars-D]", "<Astronomical Constant> Mars-Sun distance - semi major axis [m] (m=1)", 223, "[Mars-D]", "4.0", 9);
			addKeyWord("[Jupiter-R]", "<Astronomical Constant> Jupiter mean radius [m] (m=1)", 224, "[Jupiter-R]", "4.0", 9);
			addKeyWord("[Jupiter-M]", "<Astronomical Constant> Jupiter mass [kg] (kg=1)", 225, "[Jupiter-M]", "4.0", 9);
			addKeyWord("[Jupiter-D]", "<Astronomical Constant> Jupiter-Sun distance - semi major axis [m] (m=1)", 226, "[Jupiter-D]", "4.0", 9);
			addKeyWord("[Saturn-R]", "<Astronomical Constant> Saturn mean radius [m] (m=1)", 227, "[Saturn-R]", "4.0", 9);
			addKeyWord("[Saturn-M]", "<Astronomical Constant> Saturn mass [kg] (kg=1)", 228, "[Saturn-M]", "4.0", 9);
			addKeyWord("[Saturn-D]", "<Astronomical Constant> Saturn-Sun distance - semi major axis [m] (m=1)", 229, "[Saturn-D]", "4.0", 9);
			addKeyWord("[Uranus-R]", "<Astronomical Constant> Uranus mean radius [m] (m=1)", 230, "[Uranus-R]", "4.0", 9);
			addKeyWord("[Uranus-M]", "<Astronomical Constant> Uranus mass [kg] (kg=1)", 231, "[Uranus-M]", "4.0", 9);
			addKeyWord("[Uranus-D]", "<Astronomical Constant> Uranus-Sun distance - semi major axis [m] (m=1)", 232, "[Uranus-D]", "4.0", 9);
			addKeyWord("[Neptune-R]", "<Astronomical Constant> Neptune mean radius [m] (m=1)", 233, "[Neptune-R]", "4.0", 9);
			addKeyWord("[Neptune-M]", "<Astronomical Constant> Neptune mass [kg] (kg=1)", 234, "[Neptune-M]", "4.0", 9);
			addKeyWord("[Neptune-D]", "<Astronomical Constant> Neptune-Sun distance - semi major axis [m] (m=1)", 235, "[Neptune-D]", "4.0", 9);
			addKeyWord("[true]", "Boolean True represented as double, [true] = 1", 301, "[true]", "4.1", 9);
			addKeyWord("[false]", "Boolean False represented as double, [false] = 0", 302, "[false]", "4.1", 9);
			addKeyWord("[NaN]", "Not-a-Number", 999, "[NaN]", "4.1", 9);
			addKeyWord("[Uni]", "Random variable - Uniform continuous distribution U(0,1)", 1, "[Uni]", "3.0", 10);
			addKeyWord("[Int]", "Random variable - random integer", 2, "[Int]", "3.0", 10);
			addKeyWord("[Int1]", "Random variable - random integer - Uniform discrete distribution U{-10^1, 10^1}", 3, "[Int1]", "3.0", 10);
			addKeyWord("[Int2]", "Random variable - random integer - Uniform discrete distribution U{-10^2, 10^2}", 4, "[Int2]", "3.0", 10);
			addKeyWord("[Int3]", "Random variable - random integer - Uniform discrete distribution U{-10^3, 10^3}", 5, "[Int3]", "3.0", 10);
			addKeyWord("[Int4]", "Random variable - random integer - Uniform discrete distribution U{-10^4, 10^4}", 6, "[Int4]", "3.0", 10);
			addKeyWord("[Int5]", "Random variable - random integer - Uniform discrete distribution U{-10^5, 10^5}", 7, "[Int5]", "3.0", 10);
			addKeyWord("[Int6]", "Random variable - random integer - Uniform discrete distribution U{-10^6, 10^6}", 8, "[Int6]", "3.0", 10);
			addKeyWord("[Int7]", "Random variable - random integer - Uniform discrete distribution U{-10^7, 10^7}", 9, "[Int7]", "3.0", 10);
			addKeyWord("[Int8]", "Random variable - random integer - Uniform discrete distribution U{-10^8, 10^8}", 10, "[Int8]", "3.0", 10);
			addKeyWord("[Int9]", "Random variable - random integer - Uniform discrete distribution U{-10^9, 10^9}", 11, "[Int9]", "3.0", 10);
			addKeyWord("[nat]", "Random variable - random natural number including 0", 12, "[nat]", "3.0", 10);
			addKeyWord("[nat1]", "Random variable - random natural number including 0 - Uniform discrete distribution U{0, 10^1}", 13, "[nat1]", "3.0", 10);
			addKeyWord("[nat2]", "Random variable - random natural number including 0 - Uniform discrete distribution U{0, 10^2}", 14, "[nat2]", "3.0", 10);
			addKeyWord("[nat3]", "Random variable - random natural number including 0 - Uniform discrete distribution U{0, 10^3}", 15, "[nat3]", "3.0", 10);
			addKeyWord("[nat4]", "Random variable - random natural number including 0 - Uniform discrete distribution U{0, 10^4}", 16, "[nat4]", "3.0", 10);
			addKeyWord("[nat5]", "Random variable - random natural number including 0 - Uniform discrete distribution U{0, 10^5}", 17, "[nat5]", "3.0", 10);
			addKeyWord("[nat6]", "Random variable - random natural number including 0 - Uniform discrete distribution U{0, 10^6}", 18, "[nat6]", "3.0", 10);
			addKeyWord("[nat7]", "Random variable - random natural number including 0 - Uniform discrete distribution U{0, 10^7}", 19, "[nat7]", "3.0", 10);
			addKeyWord("[nat8]", "Random variable - random natural number including 0 - Uniform discrete distribution U{0, 10^8}", 20, "[nat8]", "3.0", 10);
			addKeyWord("[nat9]", "Random variable - random natural number including 0 - Uniform discrete distribution U{0, 10^9}", 21, "[nat9]", "3.0", 10);
			addKeyWord("[Nat]", "Random variable - random natural number", 22, "[Nat]", "3.0", 10);
			addKeyWord("[Nat1]", "Random variable - random natural number - Uniform discrete distribution U{1, 10^1}", 23, "[Nat1]", "3.0", 10);
			addKeyWord("[Nat2]", "Random variable - random natural number - Uniform discrete distribution U{1, 10^2}", 24, "[Nat2]", "3.0", 10);
			addKeyWord("[Nat3]", "Random variable - random natural number - Uniform discrete distribution U{1, 10^3}", 25, "[Nat3]", "3.0", 10);
			addKeyWord("[Nat4]", "Random variable - random natural number - Uniform discrete distribution U{1, 10^4}", 26, "[Nat4]", "3.0", 10);
			addKeyWord("[Nat5]", "Random variable - random natural number - Uniform discrete distribution U{1, 10^5}", 27, "[Nat5]", "3.0", 10);
			addKeyWord("[Nat6]", "Random variable - random natural number - Uniform discrete distribution U{1, 10^6}", 28, "[Nat6]", "3.0", 10);
			addKeyWord("[Nat7]", "Random variable - random natural number - Uniform discrete distribution U{1, 10^7}", 29, "[Nat7]", "3.0", 10);
			addKeyWord("[Nat8]", "Random variable - random natural number - Uniform discrete distribution U{1, 10^8}", 30, "[Nat8]", "3.0", 10);
			addKeyWord("[Nat9]", "Random variable - random natural number - Uniform discrete distribution U{1, 10^9}", 31, "[Nat9]", "3.0", 10);
			addKeyWord("[Nor]", "Random variable - Normal distribution N(0,1)", 32, "[Nor]", "3.0", 10);
			addKeyWord("@~", "Bitwise unary complement", 1, "@~a", "4.0", 11);
			addKeyWord("@&", "Bitwise AND", 2, "a @& b", "4.0", 11);
			addKeyWord("@^", "Bitwise exclusive OR", 3, "a @^ b", "4.0", 11);
			addKeyWord("@|", "Bitwise inclusive OR", 4, "a @| b", "4.0", 11);
			addKeyWord("@<<", "Signed left shift", 5, "a @<< b", "4.0", 11);
			addKeyWord("@>>", "Signed right shift", 6, "a @>> b", "4.0", 11);
			addKeyWord("[%]", "<Ratio, Fraction> Percentage = 0.01", 1, "[%]", "4.0", 12);
			addKeyWord("[%%]", "<Ratio, Fraction> Promil, Per mille = 0.001", 2, "[%%]", "4.0", 12);
			addKeyWord("[Y]", "<Metric prefix> Septillion / Yotta = 10^24", 101, "[Y]", "4.0", 12);
			addKeyWord("[sept]", "<Metric prefix> Septillion / Yotta = 10^24", 101, "[sept]", "4.0", 12);
			addKeyWord("[Z]", "<Metric prefix> Sextillion / Zetta = 10^21", 102, "[Z]", "4.0", 12);
			addKeyWord("[sext]", "<Metric prefix> Sextillion / Zetta = 10^21", 102, "[sext]", "4.0", 12);
			addKeyWord("[E]", "<Metric prefix> Quintillion / Exa = 10^18", 103, "[E]", "4.0", 12);
			addKeyWord("[quint]", "<Metric prefix> Quintillion / Exa = 10^18", 103, "[quint]", "4.0", 12);
			addKeyWord("[P]", "<Metric prefix> Quadrillion / Peta = 10^15", 104, "[P]", "4.0", 12);
			addKeyWord("[quad]", "<Metric prefix> Quadrillion / Peta = 10^15", 104, "[quad]", "4.0", 12);
			addKeyWord("[T]", "<Metric prefix> Trillion / Tera = 10^12", 105, "[T]", "4.0", 12);
			addKeyWord("[tril]", "<Metric prefix> Trillion / Tera = 10^12", 105, "[tril]", "4.0", 12);
			addKeyWord("[G]", "<Metric prefix> Billion / Giga = 10^9", 106, "[G]", "4.0", 12);
			addKeyWord("[bil]", "<Metric prefix> Billion / Giga = 10^9", 106, "[bil]", "4.0", 12);
			addKeyWord("[M]", "<Metric prefix> Million / Mega = 10^6", 107, "[M]", "4.0", 12);
			addKeyWord("[mil]", "<Metric prefix> Million / Mega = 10^6", 107, "[mil]", "4.0", 12);
			addKeyWord("[k]", "<Metric prefix> Thousand / Kilo = 10^3", 108, "[k]", "4.0", 12);
			addKeyWord("[th]", "<Metric prefix> Thousand / Kilo = 10^3", 108, "[th]", "4.0", 12);
			addKeyWord("[hecto]", "<Metric prefix> Hundred / Hecto = 10^2", 109, "[hecto]", "4.0", 12);
			addKeyWord("[hund]", "<Metric prefix> Hundred / Hecto = 10^2", 109, "[hund]", "4.0", 12);
			addKeyWord("[deca]", "<Metric prefix> Ten / Deca = 10", 110, "[deca]", "4.0", 12);
			addKeyWord("[ten]", "<Metric prefix> Ten / Deca = 10", 110, "[ten]", "4.0", 12);
			addKeyWord("[deci]", "<Metric prefix> Tenth / Deci = 0.1", 111, "[deci]", "4.0", 12);
			addKeyWord("[centi]", "<Metric prefix> Hundredth / Centi = 0.01", 112, "[centi]", "4.0", 12);
			addKeyWord("[milli]", "<Metric prefix> Thousandth / Milli = 0.001", 113, "[milli]", "4.0", 12);
			addKeyWord("[mic]", "<Metric prefix> Millionth / Micro = 10^-6", 114, "[mic]", "4.0", 12);
			addKeyWord("[n]", "<Metric prefix> Billionth / Nano = 10^-9", 115, "[n]", "4.0", 12);
			addKeyWord("[p]", "<Metric prefix> Trillionth / Pico = 10^-12", 116, "[p]", "4.0", 12);
			addKeyWord("[f]", "<Metric prefix> Quadrillionth / Femto = 10^-15", 117, "[f]", "4.0", 12);
			addKeyWord("[a]", "<Metric prefix> Quintillionth / Atoo = 10^-18", 118, "[a]", "4.0", 12);
			addKeyWord("[z]", "<Metric prefix> Sextillionth / Zepto = 10^-21", 119, "[z]", "4.0", 12);
			addKeyWord("[y]", "<Metric prefix> Septillionth / Yocto = 10^-24", 120, "[y]", "4.0", 12);
			addKeyWord("[m]", "<Unit of length> Metre / Meter (m=1)", 201, "[m]", "4.0", 12);
			addKeyWord("[km]", "<Unit of length> Kilometre / Kilometer (m=1)", 202, "[km]", "4.0", 12);
			addKeyWord("[cm]", "<Unit of length> Centimetre / Centimeter (m=1)", 203, "[cm]", "4.0", 12);
			addKeyWord("[mm]", "<Unit of length> Millimetre / Millimeter (m=1)", 204, "[mm]", "4.0", 12);
			addKeyWord("[inch]", "<Unit of length> Inch (m=1)", 205, "[inch]", "4.0", 12);
			addKeyWord("[yd]", "<Unit of length> Yard (m=1)", 206, "[yd]", "4.0", 12);
			addKeyWord("[ft]", "<Unit of length> Feet (m=1)", 207, "[ft]", "4.0", 12);
			addKeyWord("[mile]", "<Unit of length> Mile (m=1)", 208, "[mile]", "4.0", 12);
			addKeyWord("[nmi]", "<Unit of length> Nautical mile (m=1)", 209, "[nmi]", "4.0", 12);
			addKeyWord("[m2]", "<Unit of area> Square metre / Square meter (m=1)", 301, "[m2]", "4.0", 12);
			addKeyWord("[cm2]", "<Unit of area> Square centimetre / Square centimeter (m=1)", 302, "[cm2]", "4.0", 12);
			addKeyWord("[mm2]", "<Unit of area> Square millimetre / Square millimeter (m=1)", 303, "[mm2]", "4.0", 12);
			addKeyWord("[are]", "<Unit of area> Are (m=1)", 304, "[are]", "4.0", 12);
			addKeyWord("[ha]", "<Unit of area> Hectare (m=1)", 305, "[ha]", "4.0", 12);
			addKeyWord("[acre]", "<Unit of area> Acre (m=1)", 306, "[acre]", "4.0", 12);
			addKeyWord("[km2]", "<Unit of area> Square kilometre / Square kilometer (m=1)", 307, "[km2]", "4.0", 12);
			addKeyWord("[mm3]", "<Unit of volume> Cubic millimetre / Cubic millimeter (m=1)", 401, "[mm3]", "4.0", 12);
			addKeyWord("[cm3]", "<Unit of volume> Cubic centimetre / Cubic centimeter (m=1)", 402, "[cm3]", "4.0", 12);
			addKeyWord("[m3]", "<Unit of volume> Cubic metre / Cubic meter (m=1)", 403, "[m3]", "4.0", 12);
			addKeyWord("[km3]", "<Unit of volume> Cubic kilometre / Cubic kilometer (m=1)", 404, "[km3]", "4.0", 12);
			addKeyWord("[ml]", "<Unit of volume> Millilitre / Milliliter (m=1)", 405, "[ml]", "4.0", 12);
			addKeyWord("[l]", "<Unit of volume> Litre / Liter (m=1)", 406, "[l]", "4.0", 12);
			addKeyWord("[gall]", "<Unit of volume> Gallon (m=1)", 407, "[gall]", "4.0", 12);
			addKeyWord("[pint]", "<Unit of volume> Pint (m=1)", 408, "[pint]", "4.0", 12);
			addKeyWord("[s]", "<Unit of time> Second (s=1)", 501, "[s]", "4.0", 12);
			addKeyWord("[ms]", "<Unit of time> Millisecond (s=1)", 502, "[ms]", "4.0", 12);
			addKeyWord("[min]", "<Unit of time> Minute (s=1)", 503, "[min]", "4.0", 12);
			addKeyWord("[h]", "<Unit of time> Hour (s=1)", 504, "[h]", "4.0", 12);
			addKeyWord("[day]", "<Unit of time> Day (s=1)", 505, "[day]", "4.0", 12);
			addKeyWord("[week]", "<Unit of time> Week (s=1)", 506, "[week]", "4.0", 12);
			addKeyWord("[yearj]", "<Unit of time> Julian year = 365.25 days (s=1)", 507, "[yearj]", "4.0", 12);
			addKeyWord("[kg]", "<Unit of mass> Kilogram (kg=1)", 508, "[kg]", "4.0", 12);
			addKeyWord("[gr]", "<Unit of mass> Gram (kg=1)", 509, "[gr]", "4.0", 12);
			addKeyWord("[mg]", "<Unit of mass> Milligram (kg=1)", 510, "[mg]", "4.0", 12);
			addKeyWord("[dag]", "<Unit of mass> Decagram (kg=1)", 511, "[dag]", "4.0", 12);
			addKeyWord("[t]", "<Unit of mass> Tonne (kg=1)", 512, "[t]", "4.0", 12);
			addKeyWord("[oz]", "<Unit of mass> Ounce (kg=1)", 513, "[oz]", "4.0", 12);
			addKeyWord("[lb]", "<Unit of mass> Pound (kg=1)", 514, "[lb]", "4.0", 12);
			addKeyWord("[b]", "<Unit of information> Bit (bit=1)", 601, "[b]", "4.0", 12);
			addKeyWord("[kb]", "<Unit of information> Kilobit (bit=1)", 602, "[kb]", "4.0", 12);
			addKeyWord("[Mb]", "<Unit of information> Megabit (bit=1)", 603, "[Mb]", "4.0", 12);
			addKeyWord("[Gb]", "<Unit of information> Gigabit (bit=1)", 604, "[Gb]", "4.0", 12);
			addKeyWord("[Tb]", "<Unit of information> Terabit (bit=1)", 605, "[Tb]", "4.0", 12);
			addKeyWord("[Pb]", "<Unit of information> Petabit (bit=1)", 606, "[Pb]", "4.0", 12);
			addKeyWord("[Eb]", "<Unit of information> Exabit (bit=1)", 607, "[Eb]", "4.0", 12);
			addKeyWord("[Zb]", "<Unit of information> Zettabit (bit=1)", 608, "[Zb]", "4.0", 12);
			addKeyWord("[Yb]", "<Unit of information> Yottabit (bit=1)", 609, "[Yb]", "4.0", 12);
			addKeyWord("[B]", "<Unit of information> Byte (bit=1)", 610, "[B]", "4.0", 12);
			addKeyWord("[kB]", "<Unit of information> Kilobyte (bit=1)", 611, "[kB]", "4.0", 12);
			addKeyWord("[MB]", "<Unit of information> Megabyte (bit=1)", 612, "[MB]", "4.0", 12);
			addKeyWord("[GB]", "<Unit of information> Gigabyte (bit=1)", 613, "[GB]", "4.0", 12);
			addKeyWord("[TB]", "<Unit of information> Terabyte (bit=1)", 614, "[TB]", "4.0", 12);
			addKeyWord("[PB]", "<Unit of information> Petabyte (bit=1)", 615, "[PB]", "4.0", 12);
			addKeyWord("[EB]", "<Unit of information> Exabyte (bit=1)", 616, "[EB]", "4.0", 12);
			addKeyWord("[ZB]", "<Unit of information> Zettabyte (bit=1)", 617, "[ZB]", "4.0", 12);
			addKeyWord("[YB]", "<Unit of information> Yottabyte (bit=1)", 618, "[YB]", "4.0", 12);
			addKeyWord("[J]", "<Unit of energy> Joule (m=1, kg=1, s=1)", 701, "[J]", "4.0", 12);
			addKeyWord("[eV]", "<Unit of energy> Electronovolt (m=1, kg=1, s=1)", 702, "[eV]", "4.0", 12);
			addKeyWord("[keV]", "<Unit of energy> Kiloelectronovolt (m=1, kg=1, s=1)", 703, "[keV]", "4.0", 12);
			addKeyWord("[MeV]", "<Unit of energy> Megaelectronovolt (m=1, kg=1, s=1)", 704, "[MeV]", "4.0", 12);
			addKeyWord("[GeV]", "<Unit of energy> Gigaelectronovolt (m=1, kg=1, s=1)", 705, "[GeV]", "4.0", 12);
			addKeyWord("[TeV]", "<Unit of energy> Teraelectronovolt (m=1, kg=1, s=1)", 706, "[TeV]", "4.0", 12);
			addKeyWord("[m/s]", "<Unit of speed> Metre / Meter per second (m=1, s=1)", 801, "[m/s]", "4.0", 12);
			addKeyWord("[km/h]", "<Unit of speed> Kilometre / Kilometer per hour (m=1, s=1)", 802, "[km/h]", "4.0", 12);
			addKeyWord("[mi/h]", "<Unit of speed> Mile per hour (m=1, s=1)", 803, "[mi/h]", "4.0", 12);
			addKeyWord("[knot]", "<Unit of speed> Knot (m=1, s=1)", 804, "[knot]", "4.0", 12);
			addKeyWord("[m/s2]", "<Unit of acceleration> Metre / Meter per square second (m=1, s=1)", 901, "[m/s2]", "4.0", 12);
			addKeyWord("[km/h2]", "<Unit of acceleration> Kilometre / Kilometer per square hour (m=1, s=1)", 902, "[km/h2]", "4.0", 12);
			addKeyWord("[mi/h2]", "<Unit of acceleration> Mile per square hour (m=1, s=1)", 903, "[mi/h2]", "4.0", 12);
			addKeyWord("[rad]", "<Unit of angle> Radian (rad=1)", 1001, "[rad]", "4.0", 12);
			addKeyWord("[deg]", "<Unit of angle> Degree of arc (rad=1)", 1002, "[deg]", "4.0", 12);
			addKeyWord("[']", "<Unit of angle> Minute of arc (rad=1)", 1003, "[']", "4.0", 12);
			addKeyWord("['']", "<Unit of angle> Second of arc (rad=1)", 1004, "['']", "4.0", 12);
			if (UDFExpression)
			{
				addUDFSpecificParserKeyWords();
			}
		}
		addKeyWord("(", "Left parentheses", 1, "( ... )", "1.0", 20);
		addKeyWord(")", "Right parentheses", 2, "( ... )", "1.0", 20);
		addKeyWord(",", "Comma (function parameters)", 3, "(a1, ... ,an)", "1.0", 20);
		addKeyWord(";", "Semicolon (function parameters)", 3, "(a1; ... ;an)", "1.0", 20);
		addKeyWord("[+-]?(([0-9]([0-9])*)?\\.[0-9]([0-9])*|[0-9]([0-9])*)([eE][+-]?[0-9]([0-9])*)?", "Regullar expression for decimal numbers", 1, "Integer (since v.1.0): 1, -2; Decimal (since v.1.0): 0.2, -0.3, 1.2; Leading zero (since v.4.1): 001, -002.1; Scientific notation (since v.4.2): 1.2e-10, 1.2e+10, 2.3e10; No leading zero (since v.4.2): .2, -.212; Fractions (since v.4.2): 1_2, 2_1_3, 14_3; Other systems (since v.4.1): b1.111, b2.1001, b3.12021, b16.af12, h.af1, b.1001, o.0127", "1.0", 0);
		addKeyWord(" ", "Blank (whitespace) character", 4, " ", "4.2", 20);
	}

	private void addArgumentsKeyWords()
	{
		int count = argumentsList.Count;
		for (int i = 0; i < count; i++)
		{
			Argument argument = argumentsList[i];
			if (argument.getArgumentType() != 3)
			{
				addKeyWord(argument.getArgumentName(), argument.getDescription(), i, argument.getArgumentName(), "", 101);
			}
			else
			{
				addKeyWord(argument.getArgumentName(), argument.getDescription(), i, argument.getArgumentName() + "(n)", "", 102);
			}
		}
	}

	private void addFunctionsKeyWords()
	{
		int count = functionsList.Count;
		for (int i = 0; i < count; i++)
		{
			Function function = functionsList[i];
			string text = function.getFunctionName() + "(";
			int parametersNumber = function.getParametersNumber();
			for (int j = 0; j < parametersNumber; j++)
			{
				text += function.getParameterName(j);
				if (parametersNumber > 1 && j < parametersNumber - 1)
				{
					text += ",";
				}
			}
			text += ")";
			addKeyWord(function.getFunctionName(), function.getDescription(), i, text, "", 103);
		}
	}

	private void addConstantsKeyWords()
	{
		int count = constantsList.Count;
		for (int i = 0; i < count; i++)
		{
			Constant constant = constantsList[i];
			addKeyWord(constant.getConstantName(), constant.getDescription(), i, constant.getConstantName(), "", 104);
		}
	}

	private void validateParserKeyWords()
	{
		if (!mXparser.overrideBuiltinTokens)
		{
			return;
		}
		List<string> list = new List<string>();
		foreach (Argument arguments in argumentsList)
		{
			list.Add(arguments.getArgumentName());
		}
		foreach (Function functions in functionsList)
		{
			list.Add(functions.getFunctionName());
		}
		foreach (Constant constants in constantsList)
		{
			list.Add(constants.getConstantName());
		}
		if (list.Count == 0)
		{
			return;
		}
		List<KeyWord> list2 = new List<KeyWord>();
		foreach (KeyWord keyWords in keyWordsList)
		{
			if (list.Contains(keyWords.wordString))
			{
				list2.Add(keyWords);
			}
		}
		if (list2.Count == 0)
		{
			return;
		}
		foreach (KeyWord item in list2)
		{
			keyWordsList.Remove(item);
		}
	}

	private void addKeyWord(string wordString, string wordDescription, int wordId, string wordSyntax, string wordSince, int wordTypeId)
	{
		if ((mXparser.tokensToRemove.Count > 0 || mXparser.tokensToModify.Count > 0) && (wordTypeId == 4 || wordTypeId == 5 || wordTypeId == 6 || wordTypeId == 7 || wordTypeId == 8 || wordTypeId == 9 || wordTypeId == 10 || wordTypeId == 12))
		{
			if (mXparser.tokensToRemove.Count > 0 && mXparser.tokensToRemove.Contains(wordString))
			{
				return;
			}
			if (mXparser.tokensToModify.Count > 0)
			{
				foreach (TokenModification item in mXparser.tokensToModify)
				{
					if (item.currentToken.Equals(wordString))
					{
						wordString = item.newToken;
						if (item.newTokenDescription != null)
						{
							wordDescription = item.newTokenDescription;
						}
						wordSyntax = wordSyntax.Replace(item.currentToken, item.newToken);
					}
				}
			}
		}
		keyWordsList.Add(new KeyWord(wordString, wordDescription, wordId, wordSyntax, wordSince, wordTypeId));
	}

	private void checkOtherNumberBases(org.mariuszgromada.math.mxparser.parsertokens.Token token)
	{
		int num = 0;
		int length = token.tokenStr.Length;
		if (length >= 2 && token.tokenStr[1] == '.')
		{
			num = 1;
		}
		if (num == 0 && length >= 3 && token.tokenStr[2] == '.')
		{
			num = 2;
		}
		if (num == 0 && length >= 4 && token.tokenStr[3] == '.')
		{
			num = 3;
		}
		if (num != 0)
		{
			string text = token.tokenStr.Substring(0, num).ToLower();
			string numberLiteral = "";
			if (length > num + 1)
			{
				numberLiteral = token.tokenStr.Substring(num + 1);
			}
			int num2 = 0;
			if (text.Equals("b"))
			{
				num2 = 2;
			}
			else if (text.Equals("o"))
			{
				num2 = 8;
			}
			else if (text.Equals("h"))
			{
				num2 = 16;
			}
			else if (text.Equals("b1"))
			{
				num2 = 1;
			}
			else if (text.Equals("b2"))
			{
				num2 = 2;
			}
			else if (text.Equals("b3"))
			{
				num2 = 3;
			}
			else if (text.Equals("b4"))
			{
				num2 = 4;
			}
			else if (text.Equals("b5"))
			{
				num2 = 5;
			}
			else if (text.Equals("b6"))
			{
				num2 = 6;
			}
			else if (text.Equals("b7"))
			{
				num2 = 7;
			}
			else if (text.Equals("b8"))
			{
				num2 = 8;
			}
			else if (text.Equals("b9"))
			{
				num2 = 9;
			}
			else if (text.Equals("b10"))
			{
				num2 = 10;
			}
			else if (text.Equals("b11"))
			{
				num2 = 11;
			}
			else if (text.Equals("b12"))
			{
				num2 = 12;
			}
			else if (text.Equals("b13"))
			{
				num2 = 13;
			}
			else if (text.Equals("b14"))
			{
				num2 = 14;
			}
			else if (text.Equals("b15"))
			{
				num2 = 15;
			}
			else if (text.Equals("b16"))
			{
				num2 = 16;
			}
			else if (text.Equals("b17"))
			{
				num2 = 17;
			}
			else if (text.Equals("b18"))
			{
				num2 = 18;
			}
			else if (text.Equals("b19"))
			{
				num2 = 19;
			}
			else if (text.Equals("b20"))
			{
				num2 = 20;
			}
			else if (text.Equals("b21"))
			{
				num2 = 21;
			}
			else if (text.Equals("b22"))
			{
				num2 = 22;
			}
			else if (text.Equals("b23"))
			{
				num2 = 23;
			}
			else if (text.Equals("b24"))
			{
				num2 = 24;
			}
			else if (text.Equals("b25"))
			{
				num2 = 25;
			}
			else if (text.Equals("b26"))
			{
				num2 = 26;
			}
			else if (text.Equals("b27"))
			{
				num2 = 27;
			}
			else if (text.Equals("b28"))
			{
				num2 = 28;
			}
			else if (text.Equals("b29"))
			{
				num2 = 29;
			}
			else if (text.Equals("b30"))
			{
				num2 = 30;
			}
			else if (text.Equals("b31"))
			{
				num2 = 31;
			}
			else if (text.Equals("b32"))
			{
				num2 = 32;
			}
			else if (text.Equals("b33"))
			{
				num2 = 33;
			}
			else if (text.Equals("b34"))
			{
				num2 = 34;
			}
			else if (text.Equals("b35"))
			{
				num2 = 35;
			}
			else if (text.Equals("b36"))
			{
				num2 = 36;
			}
			if (num2 > 0 && num2 <= 36)
			{
				token.tokenTypeId = 0;
				token.tokenId = 1;
				token.tokenValue = NumberTheory.convOthBase2Decimal(numberLiteral, num2);
			}
		}
	}

	private void checkFraction(org.mariuszgromada.math.mxparser.parsertokens.Token token)
	{
		if (token.tokenStr.Length >= 3 && mXparser.regexMatch(token.tokenStr, "([0-9]([0-9])*_)?[0-9]([0-9])*_[0-9]([0-9])*"))
		{
			int num = token.tokenStr.IndexOf('_');
			int num2 = token.tokenStr.IndexOf('_', num + 1);
			bool flag = false;
			if (num2 > 0)
			{
				flag = true;
			}
			double tokenValue;
			if (flag)
			{
				string s = token.tokenStr.Substring(0, num);
				string s2 = token.tokenStr.Substring(num + 1, num2 - num - 1);
				string s3 = token.tokenStr.Substring(num2 + 1);
				double num3 = double.Parse(s, NumberStyles.Float, CultureInfo.InvariantCulture);
				double num4 = double.Parse(s2, NumberStyles.Float, CultureInfo.InvariantCulture);
				double num5 = double.Parse(s3, NumberStyles.Float, CultureInfo.InvariantCulture);
				tokenValue = ((num5 != 0.0) ? (num3 + num4 / num5) : double.NaN);
			}
			else
			{
				string s4 = token.tokenStr.Substring(0, num);
				string s5 = token.tokenStr.Substring(num + 1);
				double num6 = double.Parse(s4, NumberStyles.Float, CultureInfo.InvariantCulture);
				double num7 = double.Parse(s5, NumberStyles.Float, CultureInfo.InvariantCulture);
				tokenValue = ((num7 != 0.0) ? (num6 / num7) : double.NaN);
			}
			token.tokenTypeId = 0;
			token.tokenId = 1;
			token.tokenValue = tokenValue;
		}
	}

	private void addToken(string tokenStr, KeyWord keyWord)
	{
		org.mariuszgromada.math.mxparser.parsertokens.Token token = new org.mariuszgromada.math.mxparser.parsertokens.Token();
		initialTokens.Add(token);
		token.tokenStr = tokenStr;
		token.keyWord = keyWord.wordString;
		token.tokenId = keyWord.wordId;
		token.tokenTypeId = keyWord.wordTypeId;
		if (token.tokenTypeId == 101)
		{
			token.tokenValue = argumentsList[token.tokenId].argumentValue;
		}
		else if (token.tokenTypeId == 0)
		{
			token.tokenValue = double.Parse(token.tokenStr, NumberStyles.Float, CultureInfo.InvariantCulture);
			token.keyWord = "_num_";
		}
		else if (token.tokenTypeId == -1)
		{
			checkOtherNumberBases(token);
			if (token.tokenTypeId == -1)
			{
				checkFraction(token);
			}
		}
	}

	private void tokenizeExpressionString()
	{
		keyWordsList = new List<KeyWord>();
		addParserKeyWords();
		validateParserKeyWords();
		if (!parserKeyWordsOnly)
		{
			addArgumentsKeyWords();
			addFunctionsKeyWords();
			addConstantsKeyWords();
		}
		keyWordsList.Sort(new DescKwLenComparator());
		int index = -1;
		int index2 = -1;
		int index3 = -1;
		for (int i = 0; i < keyWordsList.Count; i++)
		{
			if (keyWordsList[i].wordTypeId == 0)
			{
				index = i;
			}
			if (keyWordsList[i].wordTypeId == 1)
			{
				if (keyWordsList[i].wordId == 1)
				{
					index2 = i;
				}
				if (keyWordsList[i].wordId == 2)
				{
					index3 = i;
				}
			}
		}
		initialTokens = new List<org.mariuszgromada.math.mxparser.parsertokens.Token>();
		int length = expressionString.Length;
		if (length == 0)
		{
			return;
		}
		string text = "";
		int num = 0;
		int num2 = 0;
		for (int j = 0; j < length; j++)
		{
			char c = expressionString[j];
			if (c == ' ' || c == '\n' || c == '\r' || c == '\t' || c == '\f')
			{
				num++;
			}
			else if (num > 0)
			{
				if (num2 > 0)
				{
					text += " ";
				}
				num = 0;
			}
			if (num == 0)
			{
				text += c;
				num2++;
			}
		}
		if (text.Length == 0)
		{
			return;
		}
		int num3 = 0;
		int num4 = 0;
		string text2 = "";
		int num5 = -1;
		int num6 = -1;
		KeyWord keyWord = null;
		string text3 = "";
		double result = 0.0;
		do
		{
			int num7 = -1;
			char c2 = text[num4];
			if (c2 == '+' || c2 == '-' || c2 == '.' || c2 == '0' || c2 == '1' || c2 == '2' || c2 == '3' || c2 == '4' || c2 == '5' || c2 == '6' || c2 == '7' || c2 == '8' || c2 == '9')
			{
				for (int k = num4; k < text.Length; k++)
				{
					if (k > num4)
					{
						char c = text[k];
						if (c != '+' && c != '-' && c != '0' && c != '1' && c != '2' && c != '3' && c != '4' && c != '5' && c != '6' && c != '7' && c != '8' && c != '9' && c != '.' && c != 'e' && c != 'E')
						{
							break;
						}
					}
					if (double.TryParse(text.Substring(num4, k + 1 - num4), NumberStyles.Float, CultureInfo.InvariantCulture, out result))
					{
						num7 = k;
					}
				}
			}
			if (num7 >= 0 && num4 > 0)
			{
				char c3 = text[num4 - 1];
				if (c3 != ' ' && c3 != ',' && c3 != ';' && c3 != '|' && c3 != '&' && c3 != '+' && c3 != '-' && c3 != '*' && c3 != '\\' && c3 != '/' && c3 != '(' && c3 != ')' && c3 != '=' && c3 != '>' && c3 != '<' && c3 != '~' && c3 != '^' && c3 != '#' && c3 != '%' && c3 != '@' && c3 != '!')
				{
					num7 = -1;
				}
			}
			if (num7 >= 0 && num7 < text.Length - 1)
			{
				char c4 = text[num7 + 1];
				if (c4 != ' ' && c4 != ',' && c4 != ';' && c4 != '|' && c4 != '&' && c4 != '+' && c4 != '-' && c4 != '*' && c4 != '\\' && c4 != '/' && c4 != '(' && c4 != ')' && c4 != '=' && c4 != '>' && c4 != '<' && c4 != '~' && c4 != '^' && c4 != '#' && c4 != '%' && c4 != '@' && c4 != '!')
				{
					num7 = -1;
				}
			}
			if (num7 >= 0)
			{
				if (num5 == -1 && num4 > 0)
				{
					text2 = text.Substring(num3, num4 - num3);
					addToken(text2, new KeyWord());
				}
				c2 = text[num4];
				bool flag = true;
				if (c2 == '-' || c2 == '+')
				{
					if (initialTokens.Count > 0)
					{
						org.mariuszgromada.math.mxparser.parsertokens.Token token = initialTokens[initialTokens.Count - 1];
						flag = (((token.tokenTypeId != 1 || token.tokenId == 6 || token.tokenId == 8) && token.tokenTypeId != 3 && token.tokenTypeId != 2 && token.tokenTypeId != 11 && (token.tokenTypeId != 20 || token.tokenId != 1)) ? true : false);
					}
					else
					{
						flag = false;
					}
				}
				else
				{
					flag = false;
				}
				if (flag)
				{
					if (c2 == '-')
					{
						addToken("-", keyWordsList[index3]);
					}
					if (c2 == '+')
					{
						addToken("+", keyWordsList[index2]);
					}
					num4++;
				}
				text2 = text.Substring(num4, num7 + 1 - num4);
				addToken(text2, keyWordsList[index]);
				num4 = num7 + 1;
				num3 = num4;
				num6 = 0;
				num5 = 0;
				continue;
			}
			int num8 = -1;
			num6 = -1;
			do
			{
				num8++;
				keyWord = keyWordsList[num8];
				text3 = keyWord.wordString;
				if (num4 + text3.Length > text.Length)
				{
					continue;
				}
				if (text.Substring(num4, text3.Length).Equals(text3))
				{
					num6 = 0;
				}
				if (num6 != 0 || (keyWord.wordTypeId != 101 && keyWord.wordTypeId != 102 && keyWord.wordTypeId != 4 && keyWord.wordTypeId != 5 && keyWord.wordTypeId != 6 && keyWord.wordTypeId != 7 && keyWord.wordTypeId != 9 && keyWord.wordTypeId != 104 && keyWord.wordTypeId != 10 && keyWord.wordTypeId != 12 && keyWord.wordTypeId != 103 && keyWord.wordTypeId != 8))
				{
					continue;
				}
				if (num4 > 0)
				{
					char c3 = text[num4 - 1];
					if (c3 != ' ' && c3 != ',' && c3 != ';' && c3 != '|' && c3 != '&' && c3 != '+' && c3 != '-' && c3 != '*' && c3 != '\\' && c3 != '/' && c3 != '(' && c3 != ')' && c3 != '=' && c3 != '>' && c3 != '<' && c3 != '~' && c3 != '^' && c3 != '#' && c3 != '%' && c3 != '@' && c3 != '!')
					{
						num6 = -1;
					}
				}
				if (num6 == 0 && num4 + text3.Length < text.Length)
				{
					char c4 = text[num4 + text3.Length];
					if (c4 != ' ' && c4 != ',' && c4 != ';' && c4 != '|' && c4 != '&' && c4 != '+' && c4 != '-' && c4 != '*' && c4 != '\\' && c4 != '/' && c4 != '(' && c4 != ')' && c4 != '=' && c4 != '>' && c4 != '<' && c4 != '~' && c4 != '^' && c4 != '#' && c4 != '%' && c4 != '@' && c4 != '!')
					{
						num6 = -1;
					}
				}
			}
			while (num8 < keyWordsList.Count - 1 && num6 == -1);
			if (num6 == 0)
			{
				if (num5 == -1 && num4 > 0)
				{
					text2 = text.Substring(num3, num4 - num3);
					addToken(text2, new KeyWord());
				}
				num5 = 0;
				text2 = text.Substring(num4, text3.Length);
				if (keyWord.wordTypeId != 20 || keyWord.wordId != 4)
				{
					addToken(text2, keyWord);
				}
				num3 = num4 + text3.Length;
				num4 += text3.Length;
			}
			else
			{
				num5 = -1;
				if (num4 < text.Length)
				{
					num4++;
				}
			}
		}
		while (num4 < text.Length);
		if (num6 == -1)
		{
			text2 = text.Substring(num3, num4 - num3);
			addToken(text2, new KeyWord());
		}
		evaluateTokensLevels();
	}

	private void evaluateTokensLevels()
	{
		int num = 0;
		Stack<TokenStackElement> stack = new Stack<TokenStackElement>();
		bool precedingFunction = false;
		if (initialTokens.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < initialTokens.Count; i++)
		{
			org.mariuszgromada.math.mxparser.parsertokens.Token token = initialTokens[i];
			if (token.tokenTypeId == 4 || token.tokenTypeId == 5 || token.tokenTypeId == 6 || token.tokenTypeId == 103 || token.tokenTypeId == 8 || token.tokenTypeId == 102 || token.tokenTypeId == 7)
			{
				num++;
				precedingFunction = true;
			}
			else if (token.tokenTypeId == 20 && token.tokenId == 1)
			{
				num++;
				TokenStackElement tokenStackElement = new TokenStackElement();
				tokenStackElement.tokenId = token.tokenId;
				tokenStackElement.tokenIndex = i;
				tokenStackElement.tokenLevel = num;
				tokenStackElement.tokenTypeId = token.tokenTypeId;
				tokenStackElement.precedingFunction = precedingFunction;
				stack.Push(tokenStackElement);
				precedingFunction = false;
			}
			else
			{
				precedingFunction = false;
			}
			token.tokenLevel = num;
			if (token.tokenTypeId == 20 && token.tokenId == 2)
			{
				num--;
				if (stack.Count > 0 && stack.Pop().precedingFunction)
				{
					num--;
				}
			}
		}
	}

	private void copyInitialTokens()
	{
		tokensList = new List<org.mariuszgromada.math.mxparser.parsertokens.Token>();
		foreach (org.mariuszgromada.math.mxparser.parsertokens.Token initialToken in initialTokens)
		{
			tokensList.Add(initialToken.clone());
		}
	}

	public List<org.mariuszgromada.math.mxparser.parsertokens.Token> getCopyOfInitialTokens()
	{
		List<org.mariuszgromada.math.mxparser.parsertokens.Token> list = new List<org.mariuszgromada.math.mxparser.parsertokens.Token>();
		if (expressionString.Length == 0)
		{
			return list;
		}
		tokenizeExpressionString();
		if (initialTokens.Count == 0)
		{
			return list;
		}
		for (int i = 0; i < initialTokens.Count; i++)
		{
			org.mariuszgromada.math.mxparser.parsertokens.Token token = initialTokens[i];
			if (token.tokenTypeId == -1)
			{
				if (mXparser.regexMatch(token.tokenStr, "\\[([a-zA-Z_])+([a-zA-Z0-9_])*\\]"))
				{
					token.looksLike = "unit/const";
				}
				else if (mXparser.regexMatch(token.tokenStr, "([a-zA-Z_])+([a-zA-Z0-9_])*"))
				{
					token.looksLike = "argument";
					if (i < initialTokens.Count - 1)
					{
						org.mariuszgromada.math.mxparser.parsertokens.Token token2 = initialTokens[i + 1];
						if (token2.tokenTypeId == 20 && token2.tokenId == 1)
						{
							token.looksLike = "function";
						}
					}
				}
				else
				{
					token.looksLike = "error";
				}
			}
			list.Add(token.clone());
		}
		return list;
	}

	public string[] getMissingUserDefinedArguments()
	{
		List<org.mariuszgromada.math.mxparser.parsertokens.Token> copyOfInitialTokens = getCopyOfInitialTokens();
		List<string> list = new List<string>();
		foreach (org.mariuszgromada.math.mxparser.parsertokens.Token item in copyOfInitialTokens)
		{
			if (item.looksLike.Equals("argument") && !list.Contains(item.tokenStr))
			{
				list.Add(item.tokenStr);
			}
		}
		int count = list.Count;
		string[] array = new string[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = list[i];
		}
		return array;
	}

	public string[] getMissingUserDefinedUnits()
	{
		List<org.mariuszgromada.math.mxparser.parsertokens.Token> copyOfInitialTokens = getCopyOfInitialTokens();
		List<string> list = new List<string>();
		foreach (org.mariuszgromada.math.mxparser.parsertokens.Token item in copyOfInitialTokens)
		{
			if (item.looksLike.Equals("unit/const") && !list.Contains(item.tokenStr))
			{
				list.Add(item.tokenStr);
			}
		}
		int count = list.Count;
		string[] array = new string[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = list[i];
		}
		return array;
	}

	public string[] getMissingUserDefinedFunctions()
	{
		List<org.mariuszgromada.math.mxparser.parsertokens.Token> copyOfInitialTokens = getCopyOfInitialTokens();
		List<string> list = new List<string>();
		foreach (org.mariuszgromada.math.mxparser.parsertokens.Token item in copyOfInitialTokens)
		{
			if (item.looksLike.Equals("function") && !list.Contains(item.tokenStr))
			{
				list.Add(item.tokenStr);
			}
		}
		int count = list.Count;
		string[] array = new string[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = list[i];
		}
		return array;
	}

	internal List<org.mariuszgromada.math.mxparser.parsertokens.Token> getInitialTokens()
	{
		return initialTokens;
	}

	private static string getLeftSpaces(string maxStr, string str)
	{
		string text = "";
		for (int i = 0; i < maxStr.Length - str.Length; i++)
		{
			text += " ";
		}
		return text + str;
	}

	private static string getRightSpaces(string maxStr, string str)
	{
		string text = "";
		for (int i = 0; i < maxStr.Length - str.Length; i++)
		{
			text = " " + text;
		}
		return str + text;
	}

	private void showParsing(int lPos, int rPos)
	{
		mXparser.consolePrint(" ---> ");
		for (int i = lPos; i <= rPos; i++)
		{
			org.mariuszgromada.math.mxparser.parsertokens.Token token = tokensList[i];
			if (token.tokenTypeId == 0)
			{
				mXparser.consolePrint(token.tokenValue + " ");
			}
			else
			{
				mXparser.consolePrint(token.tokenStr + " ");
			}
		}
		mXparser.consolePrint(" ... ");
	}

	private void showKeyWords()
	{
		int count = keyWordsList.Count;
		string maxStr = "KEY_WORD";
		mXparser.consolePrintln("KEY WORDS:");
		mXparser.consolePrintln(" -------------------------------------------");
		mXparser.consolePrintln("|      IDX | KEY_WORD |       ID |  TYPE_ID |");
		mXparser.consolePrintln(" -------------------------------------------");
		for (int i = 0; i < count; i++)
		{
			KeyWord keyWord = keyWordsList[i];
			string leftSpaces = getLeftSpaces(maxStr, i.ToString());
			string leftSpaces2 = getLeftSpaces(maxStr, keyWord.wordString);
			string leftSpaces3 = getLeftSpaces(maxStr, keyWord.wordId.ToString());
			string leftSpaces4 = getLeftSpaces(maxStr, keyWord.wordTypeId.ToString());
			mXparser.consolePrintln("| " + leftSpaces + " | " + leftSpaces2 + " | " + leftSpaces3 + " | " + leftSpaces4 + " |");
		}
		mXparser.consolePrintln(" -------------------------------------------");
	}

	public string getHelp()
	{
		return getHelp("");
	}

	public string getHelp(string word)
	{
		keyWordsList = new List<KeyWord>();
		string text = "Help content: \n\n";
		addParserKeyWords();
		validateParserKeyWords();
		if (!parserKeyWordsOnly)
		{
			addArgumentsKeyWords();
			addFunctionsKeyWords();
			addConstantsKeyWords();
		}
		text = text + getLeftSpaces("12345", "#") + "  " + getRightSpaces("01234567890123456789", "key word") + getRightSpaces("                        ", "type") + getRightSpaces("0123456789012345678901234567890123456789012345", "syntax") + getRightSpaces("012345", "since") + "description\n";
		text = text + getLeftSpaces("12345", "-") + "  " + getRightSpaces("01234567890123456789", "--------") + getRightSpaces("                        ", "----") + getRightSpaces("0123456789012345678901234567890123456789012345", "------") + getRightSpaces("012345", "-----") + "-----------\n";
		keyWordsList.Sort(new KwTypeComparator());
		int count = keyWordsList.Count;
		for (int i = 0; i < count; i++)
		{
			KeyWord keyWord = keyWordsList[i];
			string text2 = "";
			string str = keyWord.wordString;
			switch (keyWord.wordTypeId)
			{
			case 20:
				text2 = "Parser Symbol";
				break;
			case 0:
				text2 = "number";
				str = "_number_";
				break;
			case 1:
				text2 = "Operator";
				break;
			case 2:
				text2 = "Boolean Operator";
				break;
			case 3:
				text2 = "Binary Relation";
				break;
			case 4:
				text2 = "Unary Function";
				break;
			case 5:
				text2 = "Binary Function";
				break;
			case 6:
				text2 = "3-args Function";
				break;
			case 7:
				text2 = "Variadic Function";
				break;
			case 8:
				text2 = "Calculus Operator";
				break;
			case 10:
				text2 = "Random Variable";
				break;
			case 9:
				text2 = "Constant Value";
				break;
			case 101:
				text2 = "User defined argument";
				break;
			case 102:
				text2 = "User defined recursive argument";
				break;
			case 103:
				text2 = "User defined function";
				break;
			case 104:
				text2 = "User defined constant";
				break;
			case 12:
				text2 = "Unit";
				break;
			case 11:
				text2 = "Bitwise Operator";
				break;
			}
			string text3 = getLeftSpaces("12345", (i + 1).ToString()) + ". " + getRightSpaces("01234567890123456789", str) + getRightSpaces("                        ", "<" + text2 + ">") + getRightSpaces("0123456789012345678901234567890123456789012345", keyWord.syntax) + getRightSpaces("012345", keyWord.since) + keyWord.description + "\n";
			if (text3.ToLower().IndexOf(word.ToLower()) >= 0)
			{
				text += text3;
			}
		}
		return text;
	}

	public List<KeyWord> getKeyWords()
	{
		return getKeyWords("");
	}

	public List<KeyWord> getKeyWords(string query)
	{
		keyWordsList = new List<KeyWord>();
		List<KeyWord> list = new List<KeyWord>();
		addParserKeyWords();
		validateParserKeyWords();
		if (!parserKeyWordsOnly)
		{
			addArgumentsKeyWords();
			addFunctionsKeyWords();
			addConstantsKeyWords();
		}
		keyWordsList.Sort(new KwTypeComparator());
		foreach (KeyWord keyWords in keyWordsList)
		{
			if (("str=" + keyWords.wordString + " desc=" + keyWords.description + " syn=" + keyWords.syntax + " sin=" + keyWords.since + " wid=" + keyWords.wordId + " tid=" + keyWords.wordTypeId).ToLower().IndexOf(query.ToLower()) >= 0)
			{
				list.Add(keyWords);
			}
		}
		return list;
	}

	private void showTokens()
	{
		showTokens(tokensList);
	}

	internal static void showTokens(List<org.mariuszgromada.math.mxparser.parsertokens.Token> tokensList)
	{
		string maxStr = "TokenTypeId";
		mXparser.consolePrintln(" --------------------");
		mXparser.consolePrintln("| Expression tokens: |");
		mXparser.consolePrintln(" ---------------------------------------------------------------------------------------------------------------");
		mXparser.consolePrintln("|    TokenIdx |       Token |        KeyW |     TokenId | TokenTypeId |  TokenLevel |  TokenValue |   LooksLike |");
		mXparser.consolePrintln(" ---------------------------------------------------------------------------------------------------------------");
		if (tokensList == null)
		{
			mXparser.consolePrintln("NULL tokens list");
			return;
		}
		int count = tokensList.Count;
		for (int i = 0; i < count; i++)
		{
			string leftSpaces = getLeftSpaces(maxStr, i.ToString());
			string leftSpaces2 = getLeftSpaces(maxStr, tokensList[i].tokenStr);
			string leftSpaces3 = getLeftSpaces(maxStr, tokensList[i].keyWord);
			string leftSpaces4 = getLeftSpaces(maxStr, tokensList[i].tokenId.ToString());
			string leftSpaces5 = getLeftSpaces(maxStr, tokensList[i].tokenTypeId.ToString());
			string leftSpaces6 = getLeftSpaces(maxStr, tokensList[i].tokenLevel.ToString());
			string leftSpaces7 = getLeftSpaces(maxStr, tokensList[i].tokenValue.ToString());
			string leftSpaces8 = getLeftSpaces(maxStr, tokensList[i].looksLike);
			mXparser.consolePrintln("| " + leftSpaces + " | " + leftSpaces2 + " | " + leftSpaces3 + " | " + leftSpaces4 + " | " + leftSpaces5 + " | " + leftSpaces6 + " | " + leftSpaces7 + " | " + leftSpaces8 + " |");
		}
		mXparser.consolePrintln(" ---------------------------------------------------------------------------------------------------------------");
	}

	private void showInitialTokens()
	{
		showTokens(initialTokens);
	}

	private void showArguments()
	{
		foreach (Argument arguments in argumentsList)
		{
			bool flag = arguments.getVerboseMode();
			arguments.setSilentMode();
			printSystemInfo(arguments.getArgumentName() + " = " + arguments.getArgumentValue() + "\n", withExpressionString: true);
			if (flag)
			{
				arguments.setVerboseMode();
			}
		}
	}

	private void printSystemInfo(string info, bool withExpressionString)
	{
		if (withExpressionString)
		{
			mXparser.consolePrint("[" + description + "][" + expressionString + "] " + info);
		}
		else
		{
			mXparser.consolePrint(info);
		}
	}

	internal Expression clone()
	{
		Expression expression = new Expression(this);
		if (initialTokens != null && initialTokens.Count > 0)
		{
			expression.initialTokens = createInitialTokens(0, initialTokens.Count - 1, initialTokens);
		}
		return expression;
	}
}
