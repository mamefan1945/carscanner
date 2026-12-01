using System;
using System.Collections.Generic;
using org.mariuszgromada.math.mxparser.mathcollection;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser.regressiontesting;

[CLSCompliant(true)]
public class RegTestExpressionAPI
{
	public static int Start(int fractionIterations)
	{
		long num = mXparser.currentTimeMillis();
		Constant constant = new Constant("c1", 1.0);
		Constant constant2 = new Constant("c2", 2.0);
		Constant constant3 = new Constant("c3", 3.0);
		Constant constant4 = new Constant("c5", 5.0);
		Constant constant5 = new Constant("c6", 6.0);
		Function function = new Function("f1", "1", "x");
		Function function2 = new Function("f2", "2", "x");
		Function function3 = new Function("f3", "3", "x");
		Function function4 = new Function("f4", "4", "x");
		Function function5 = new Function("f6", "6", "x");
		Function function6 = new Function("f7", "7", "x");
		Argument argument = new Argument("a1", 1.0);
		Argument argument2 = new Argument("a2", 2.0);
		Argument argument3 = new Argument("a3", 3.0);
		Argument argument4 = new Argument("a4", 4.0);
		Argument argument5 = new Argument("a5", 5.0);
		Argument argument6 = new Argument("a6", 6.0);
		Argument argument7 = new Argument("a7", 7.0);
		bool[] array = new bool[100];
		for (int num2 = 0; num2 < 100; num2++)
		{
			array[num2] = false;
		}
		int num3 = -1;
		num3++;
		Expression expression = new Expression();
		if (expression.getExpressionString().Equals("") && expression.getArgumentsNumber() == 0 && expression.getConstantsNumber() == 0 && expression.getFunctionsNumber() == 0)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("a1+c2", argument, argument2, argument3, argument4, argument5);
		if (expression.getExpressionString().Equals("a1+c2") && expression.getArgumentsNumber() == 5 && expression.getConstantsNumber() == 0 && expression.getFunctionsNumber() == 0)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("a1+c2", argument, function, argument2, function2, argument3, argument4, function3, argument5, function4);
		if (expression.getExpressionString().Equals("a1+c2") && expression.getArgumentsNumber() == 5 && expression.getConstantsNumber() == 0 && expression.getFunctionsNumber() == 4)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("a1+c2", argument, argument2, constant, constant2, argument3, argument4, constant4, argument5, function, function2, function3, function4);
		if (expression.getExpressionString().Equals("a1+c2") && expression.getArgumentsNumber() == 5 && expression.getConstantsNumber() == 3 && expression.getFunctionsNumber() == 4)
		{
			array[num3] = true;
		}
		num3++;
		bool flag = expression.checkSyntax();
		expression.setExpressionString("c2+a1");
		bool syntaxStatus = expression.getSyntaxStatus();
		bool flag2 = expression.checkSyntax();
		string expressionString = expression.getExpressionString();
		bool syntaxStatus2 = expression.getSyntaxStatus();
		bool flag3 = expression.checkSyntax();
		expression.clearExpressionString();
		bool syntaxStatus3 = expression.getSyntaxStatus();
		bool flag4 = expression.checkSyntax();
		string expressionString2 = expression.getExpressionString();
		bool syntaxStatus4 = expression.getSyntaxStatus();
		if (expressionString.Equals("c2+a1") && expressionString2.Equals("") && flag && !syntaxStatus && flag2 && syntaxStatus2 && flag3 && !syntaxStatus3 && !flag4 && !syntaxStatus4)
		{
			array[num3] = true;
		}
		num3++;
		expression.setExpressionString("c1+a2");
		flag = expression.checkSyntax();
		expression.setDescription("opis");
		string description = expression.getDescription();
		expression.clearDescription();
		expressionString2 = expression.getDescription();
		syntaxStatus = expression.getSyntaxStatus();
		if (description.Equals("opis") && expressionString2.Equals("") && flag && syntaxStatus)
		{
			array[num3] = true;
		}
		num3++;
		flag = expression.checkSyntax();
		bool verboseMode = expression.getVerboseMode();
		expression.setVerboseMode();
		bool verboseMode2 = expression.getVerboseMode();
		expression.setSilentMode();
		bool verboseMode3 = expression.getVerboseMode();
		syntaxStatus = expression.getSyntaxStatus();
		if (!verboseMode && verboseMode2 && !verboseMode3 && flag && syntaxStatus)
		{
			array[num3] = true;
		}
		Function function7 = new Function("f(x,y)=sin(x)+cos(y)");
		Function function8 = new Function("f(x,y)=sin(x)+cos(y)+f(1,2)");
		num3++;
		flag = function7.checkSyntax();
		syntaxStatus = function8.checkSyntax();
		bool recursiveMode = function7.getRecursiveMode();
		verboseMode2 = function8.getRecursiveMode();
		if (!recursiveMode && verboseMode2 && flag && syntaxStatus)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("1+2");
		if (expression.getExpressionString().Equals("1+2") && expression.getArgumentsNumber() == 0 && expression.getConstantsNumber() == 0 && expression.getFunctionsNumber() == 0)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("1+2", argument, argument2, argument3);
		if (expression.getExpressionString().Equals("1+2") && expression.getArgumentsNumber() == 3 && expression.getConstantsNumber() == 0 && expression.getFunctionsNumber() == 0)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("1+2");
		flag = expression.checkSyntax();
		expression.addDefinitions(argument6, argument7);
		syntaxStatus = expression.getSyntaxStatus();
		flag2 = expression.checkSyntax();
		expression.addDefinitions(argument, argument2, argument3, argument4, argument5);
		syntaxStatus2 = expression.getSyntaxStatus();
		flag3 = expression.checkSyntax();
		expression.defineArguments("x1", "x2", "x3");
		syntaxStatus3 = expression.getSyntaxStatus();
		flag4 = expression.checkSyntax();
		expression.defineArgument("x", 1.0);
		syntaxStatus4 = expression.getSyntaxStatus();
		if (expression.getExpressionString().Equals("1+2") && expression.getArgumentsNumber() == 11 && expression.getConstantsNumber() == 0 && expression.getFunctionsNumber() == 0 && flag && !syntaxStatus && flag2 && !syntaxStatus2 && flag3 && !syntaxStatus3 && flag4 && !syntaxStatus4)
		{
			array[num3] = true;
		}
		num3++;
		flag = expression.checkSyntax();
		int argumentIndex = expression.getArgumentIndex("asdsa");
		int argumentIndex2 = expression.getArgumentIndex("x1");
		Argument argument8 = expression.getArgument("asasas");
		Argument argument9 = expression.getArgument("a2");
		Argument argument10 = expression.getArgument(-1);
		Argument argument11 = expression.getArgument(23);
		Argument argument12 = expression.getArgument(1);
		int argumentsNumber = expression.getArgumentsNumber();
		syntaxStatus = expression.getSyntaxStatus();
		if (argumentIndex == -1 && argumentIndex2 == 7 && argument8 == null && argument9 == argument2 && argument10 == null && argument11 == null && argument12 == argument7 && argumentsNumber == 11 && flag && syntaxStatus)
		{
			array[num3] = true;
		}
		num3++;
		flag = expression.checkSyntax();
		double argumentValue = expression.getArgumentValue("a1");
		syntaxStatus = expression.getSyntaxStatus();
		expression.setArgumentValue("asds", 1.0);
		flag2 = expression.getSyntaxStatus();
		syntaxStatus2 = expression.checkSyntax();
		expression.setArgumentValue("a1", 10.0);
		syntaxStatus2 = expression.getSyntaxStatus();
		double argumentValue2 = expression.getArgumentValue("asdfasdf");
		double argumentValue3 = expression.getArgumentValue("a1");
		flag3 = expression.getSyntaxStatus();
		if (argumentValue == 1.0 && double.IsNaN(argumentValue2) && argumentValue3 == 10.0 && flag && syntaxStatus && flag2 && syntaxStatus2 && flag3)
		{
			array[num3] = true;
		}
		num3++;
		expression.setExpressionString("1+2");
		flag = expression.checkSyntax();
		argumentsNumber = expression.getArgumentsNumber();
		expression.removeArguments("asfdf");
		syntaxStatus = expression.getSyntaxStatus();
		int argumentsNumber2 = expression.getArgumentsNumber();
		expression.removeArguments("x1", "x2");
		int argumentsNumber3 = expression.getArgumentsNumber();
		flag2 = expression.checkSyntax();
		expression.removeArguments(argument3);
		int argumentsNumber4 = expression.getArgumentsNumber();
		expression.removeArguments(argument, argument2);
		syntaxStatus2 = expression.getSyntaxStatus();
		int argumentsNumber5 = expression.getArgumentsNumber();
		flag3 = expression.checkSyntax();
		expression.removeAllArguments();
		int argumentsNumber6 = expression.getArgumentsNumber();
		syntaxStatus3 = expression.getSyntaxStatus();
		if (argumentsNumber2 == argumentsNumber && argumentsNumber2 - argumentsNumber3 == 2 && argumentsNumber3 - argumentsNumber4 == 1 && argumentsNumber4 - argumentsNumber5 == 2 && argumentsNumber6 == 0 && flag && !syntaxStatus && flag2 && !syntaxStatus2 && flag3 && !syntaxStatus3)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("1+2", new Constant("a=5"));
		flag = expression.checkSyntax();
		expression.addDefinitions(constant4, constant5);
		syntaxStatus = expression.getSyntaxStatus();
		flag2 = expression.checkSyntax();
		expression.addDefinitions(constant, constant2, constant3, constant4, constant5);
		syntaxStatus2 = expression.getSyntaxStatus();
		flag3 = expression.checkSyntax();
		expression.defineConstant("cx1", 1.0);
		expression.removeDefinitions(constant4, constant5);
		syntaxStatus3 = expression.checkSyntax();
		expression.removeDefinitions(constant4, constant5);
		if (expression.getExpressionString().Equals("1+2") && expression.getArgumentsNumber() == 0 && expression.getConstantsNumber() == 5 && expression.getFunctionsNumber() == 0 && flag && !syntaxStatus && flag2 && !syntaxStatus2 && !flag3 && syntaxStatus3)
		{
			array[num3] = true;
		}
		num3++;
		flag = expression.checkSyntax();
		int constantIndex = expression.getConstantIndex("asdsa");
		argumentIndex2 = expression.getConstantIndex("c6");
		Constant constant6 = expression.getConstant("asasas");
		Constant constant7 = expression.getConstant("c1");
		Constant constant8 = expression.getConstant(-1);
		Constant constant9 = expression.getConstant(23);
		Constant constant10 = expression.getConstant(1);
		argumentsNumber = expression.getConstantsNumber();
		syntaxStatus = expression.getSyntaxStatus();
		if (constantIndex == -1 && argumentIndex2 == -1 && constant6 == null && constant7 == constant && constant8 == null && constant9 == null && constant10 == constant && argumentsNumber == 5 && flag && syntaxStatus)
		{
			array[num3] = true;
		}
		num3++;
		expression.defineConstant("cx2", 1.0);
		expression.setExpressionString("1+2");
		flag = expression.checkSyntax();
		argumentsNumber = expression.getConstantsNumber();
		expression.removeConstants("asfdf");
		syntaxStatus = expression.getSyntaxStatus();
		argumentsNumber2 = expression.getConstantsNumber();
		expression.removeConstants("cx1", "cx2");
		argumentsNumber3 = expression.getConstantsNumber();
		flag2 = expression.checkSyntax();
		expression.removeConstants(constant);
		argumentsNumber4 = expression.getConstantsNumber();
		expression.removeConstants(constant2, constant3);
		syntaxStatus2 = expression.getSyntaxStatus();
		argumentsNumber5 = expression.getConstantsNumber();
		flag3 = expression.checkSyntax();
		expression.removeAllConstants();
		argumentsNumber6 = expression.getConstantsNumber();
		syntaxStatus3 = expression.getSyntaxStatus();
		if (argumentsNumber2 == argumentsNumber && argumentsNumber2 - argumentsNumber3 == 2 && argumentsNumber3 - argumentsNumber4 == 1 && argumentsNumber4 - argumentsNumber5 == 2 && argumentsNumber6 == 0 && flag && !syntaxStatus && flag2 && !syntaxStatus2 && flag3 && !syntaxStatus3)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("1+2");
		flag = expression.checkSyntax();
		expression.addDefinitions(function5, function6);
		syntaxStatus = expression.getSyntaxStatus();
		flag2 = expression.checkSyntax();
		expression.addDefinitions(function, function2, function3, function4, function5);
		syntaxStatus2 = expression.getSyntaxStatus();
		expression.removeDefinitions(function5);
		flag3 = expression.checkSyntax();
		expression.defineFunction("ff1", "1", "x");
		syntaxStatus3 = expression.getSyntaxStatus();
		if (expression.getExpressionString().Equals("1+2") && expression.getArgumentsNumber() == 0 && expression.getConstantsNumber() == 0 && expression.getFunctionsNumber() == 7 && flag && !syntaxStatus && flag2 && !syntaxStatus2 && flag3 && !syntaxStatus3)
		{
			array[num3] = true;
		}
		num3++;
		flag = expression.checkSyntax();
		int functionIndex = expression.getFunctionIndex("asdsa");
		argumentIndex2 = expression.getFunctionIndex("f7");
		Function function9 = expression.getFunction("asasas");
		Function function10 = expression.getFunction("f1");
		Function function11 = expression.getFunction(-1);
		Function function12 = expression.getFunction(23);
		Function function13 = expression.getFunction(0);
		argumentsNumber = expression.getFunctionsNumber();
		syntaxStatus = expression.getSyntaxStatus();
		if (functionIndex == -1 && argumentIndex2 == 0 && function9 == null && function10 == function && function11 == null && function12 == null && function13 == function6 && argumentsNumber == 7 && flag && syntaxStatus)
		{
			array[num3] = true;
		}
		num3++;
		expression.setExpressionString("1+2");
		flag = expression.checkSyntax();
		argumentsNumber = expression.getFunctionsNumber();
		expression.removeFunctions("asfdf");
		syntaxStatus = expression.getSyntaxStatus();
		argumentsNumber2 = expression.getFunctionsNumber();
		expression.removeFunctions("f1", "f2");
		argumentsNumber3 = expression.getFunctionsNumber();
		flag2 = expression.checkSyntax();
		expression.removeFunctions(function3);
		argumentsNumber4 = expression.getFunctionsNumber();
		expression.removeFunctions(function5, function6);
		syntaxStatus2 = expression.getSyntaxStatus();
		argumentsNumber5 = expression.getFunctionsNumber();
		flag3 = expression.checkSyntax();
		expression.removeAllFunctions();
		argumentsNumber6 = expression.getFunctionsNumber();
		syntaxStatus3 = expression.getSyntaxStatus();
		if (argumentsNumber2 == argumentsNumber && argumentsNumber2 - argumentsNumber3 == 2 && argumentsNumber3 - argumentsNumber4 == 1 && argumentsNumber4 - argumentsNumber5 == 2 && argumentsNumber6 == 0 && flag && !syntaxStatus && flag2 && !syntaxStatus2 && flag3 && !syntaxStatus3)
		{
			array[num3] = true;
		}
		num3++;
		flag = expression.checkSyntax();
		argumentValue = expression.calculate();
		syntaxStatus = expression.getSyntaxStatus();
		if (flag && syntaxStatus && argumentValue == 3.0)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("1+(2+3)-sin(10)");
		List<Token> copyOfInitialTokens = expression.getCopyOfInitialTokens();
		mXparser.consolePrintTokens(copyOfInitialTokens);
		if (copyOfInitialTokens[0].tokenStr.Equals("1") && copyOfInitialTokens[1].tokenStr.Equals("+") && copyOfInitialTokens[2].tokenStr.Equals("(") && copyOfInitialTokens[3].tokenStr.Equals("2") && copyOfInitialTokens[4].tokenStr.Equals("+") && copyOfInitialTokens[5].tokenStr.Equals("3") && copyOfInitialTokens[6].tokenStr.Equals(")") && copyOfInitialTokens[7].tokenStr.Equals("-") && copyOfInitialTokens[8].tokenStr.Equals("sin") && copyOfInitialTokens[9].tokenStr.Equals("(") && copyOfInitialTokens[10].tokenStr.Equals("10") && copyOfInitialTokens[11].tokenStr.Equals(")") && copyOfInitialTokens[0].tokenTypeId == 0 && copyOfInitialTokens[1].tokenTypeId == 1 && copyOfInitialTokens[2].tokenTypeId == 20 && copyOfInitialTokens[3].tokenTypeId == 0 && copyOfInitialTokens[4].tokenTypeId == 1 && copyOfInitialTokens[5].tokenTypeId == 0 && copyOfInitialTokens[6].tokenTypeId == 20 && copyOfInitialTokens[7].tokenTypeId == 1 && copyOfInitialTokens[8].tokenTypeId == 4 && copyOfInitialTokens[9].tokenTypeId == 20 && copyOfInitialTokens[10].tokenTypeId == 0 && copyOfInitialTokens[11].tokenTypeId == 20 && copyOfInitialTokens[0].tokenLevel == 0 && copyOfInitialTokens[1].tokenLevel == 0 && copyOfInitialTokens[2].tokenLevel == 1 && copyOfInitialTokens[3].tokenLevel == 1 && copyOfInitialTokens[4].tokenLevel == 1 && copyOfInitialTokens[5].tokenLevel == 1 && copyOfInitialTokens[6].tokenLevel == 1 && copyOfInitialTokens[7].tokenLevel == 0 && copyOfInitialTokens[8].tokenLevel == 1 && copyOfInitialTokens[9].tokenLevel == 2 && copyOfInitialTokens[10].tokenLevel == 2 && copyOfInitialTokens[11].tokenLevel == 2)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("token1+toke2n*sin(token3-t3^t5)^t45+pi-pie+e");
		copyOfInitialTokens = expression.getCopyOfInitialTokens();
		mXparser.consolePrintTokens(copyOfInitialTokens);
		if (copyOfInitialTokens[0].tokenStr.Equals("token1") && copyOfInitialTokens[1].tokenStr.Equals("+") && copyOfInitialTokens[2].tokenStr.Equals("toke2n") && copyOfInitialTokens[3].tokenStr.Equals("*") && copyOfInitialTokens[4].tokenStr.Equals("sin") && copyOfInitialTokens[5].tokenStr.Equals("(") && copyOfInitialTokens[6].tokenStr.Equals("token3") && copyOfInitialTokens[7].tokenStr.Equals("-") && copyOfInitialTokens[8].tokenStr.Equals("t3") && copyOfInitialTokens[9].tokenStr.Equals("^") && copyOfInitialTokens[10].tokenStr.Equals("t5") && copyOfInitialTokens[11].tokenStr.Equals(")") && copyOfInitialTokens[12].tokenStr.Equals("^") && copyOfInitialTokens[13].tokenStr.Equals("t45") && copyOfInitialTokens[14].tokenStr.Equals("+") && copyOfInitialTokens[15].tokenStr.Equals("pi") && copyOfInitialTokens[16].tokenStr.Equals("-") && copyOfInitialTokens[17].tokenStr.Equals("pie") && copyOfInitialTokens[18].tokenStr.Equals("+") && copyOfInitialTokens[19].tokenStr.Equals("e") && copyOfInitialTokens[0].tokenTypeId == -1 && copyOfInitialTokens[1].tokenTypeId == 1 && copyOfInitialTokens[2].tokenTypeId == -1 && copyOfInitialTokens[3].tokenTypeId == 1 && copyOfInitialTokens[4].tokenTypeId == 4 && copyOfInitialTokens[5].tokenTypeId == 20 && copyOfInitialTokens[6].tokenTypeId == -1 && copyOfInitialTokens[7].tokenTypeId == 1 && copyOfInitialTokens[8].tokenTypeId == -1 && copyOfInitialTokens[9].tokenTypeId == 1 && copyOfInitialTokens[10].tokenTypeId == -1 && copyOfInitialTokens[11].tokenTypeId == 20 && copyOfInitialTokens[12].tokenTypeId == 1 && copyOfInitialTokens[13].tokenTypeId == -1 && copyOfInitialTokens[14].tokenTypeId == 1 && copyOfInitialTokens[15].tokenTypeId == 9 && copyOfInitialTokens[16].tokenTypeId == 1 && copyOfInitialTokens[17].tokenTypeId == -1 && copyOfInitialTokens[18].tokenTypeId == 1 && copyOfInitialTokens[19].tokenTypeId == 9 && copyOfInitialTokens[0].tokenLevel == 0 && copyOfInitialTokens[1].tokenLevel == 0 && copyOfInitialTokens[2].tokenLevel == 0 && copyOfInitialTokens[3].tokenLevel == 0 && copyOfInitialTokens[4].tokenLevel == 1 && copyOfInitialTokens[5].tokenLevel == 2 && copyOfInitialTokens[6].tokenLevel == 2 && copyOfInitialTokens[7].tokenLevel == 2 && copyOfInitialTokens[8].tokenLevel == 2 && copyOfInitialTokens[9].tokenLevel == 2 && copyOfInitialTokens[10].tokenLevel == 2 && copyOfInitialTokens[11].tokenLevel == 2 && copyOfInitialTokens[12].tokenLevel == 0 && copyOfInitialTokens[13].tokenLevel == 0 && copyOfInitialTokens[14].tokenLevel == 0 && copyOfInitialTokens[15].tokenLevel == 0 && copyOfInitialTokens[16].tokenLevel == 0 && copyOfInitialTokens[17].tokenLevel == 0 && copyOfInitialTokens[18].tokenLevel == 0 && copyOfInitialTokens[19].tokenLevel == 0)
		{
			array[num3] = true;
		}
		num3++;
		Function function14 = new Function("ff", new FunExt());
		if (function14.calculate(2.0, 3.0) == 6.0)
		{
			array[num3] = true;
		}
		num3++;
		function14 = new Function("ff", new FunExt());
		function14.setArgumentValue(0, 3.0);
		function14.setArgumentValue(1, 4.0);
		if (function14.calculate() == 12.0)
		{
			array[num3] = true;
		}
		num3++;
		function14 = new Function("ff", new FunExt());
		if (function14.getParametersNumber() == 2 && function14.getFunctionBodyType() == 2 && function14.checkSyntax())
		{
			array[num3] = true;
		}
		num3++;
		function14 = new Function("ff", new FunExt());
		Argument argument13 = new Argument("x = 5");
		Argument argument14 = new Argument("y = 6");
		if (function14.calculate(argument13, argument14) == 30.0)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("1pi+2pi3+((_d1(a)+(_d^_g)))))");
		copyOfInitialTokens = expression.getCopyOfInitialTokens();
		mXparser.consolePrintTokens(copyOfInitialTokens);
		if (copyOfInitialTokens[0].tokenStr.Equals("1pi") && copyOfInitialTokens[1].tokenStr.Equals("+") && copyOfInitialTokens[2].tokenStr.Equals("2pi3") && copyOfInitialTokens[3].tokenStr.Equals("+") && copyOfInitialTokens[4].tokenStr.Equals("(") && copyOfInitialTokens[5].tokenStr.Equals("(") && copyOfInitialTokens[6].tokenStr.Equals("_d1") && copyOfInitialTokens[7].tokenStr.Equals("(") && copyOfInitialTokens[8].tokenStr.Equals("a") && copyOfInitialTokens[9].tokenStr.Equals(")") && copyOfInitialTokens[10].tokenStr.Equals("+") && copyOfInitialTokens[11].tokenStr.Equals("(") && copyOfInitialTokens[12].tokenStr.Equals("_d") && copyOfInitialTokens[13].tokenStr.Equals("^") && copyOfInitialTokens[14].tokenStr.Equals("_g") && copyOfInitialTokens[15].tokenStr.Equals(")") && copyOfInitialTokens[16].tokenStr.Equals(")") && copyOfInitialTokens[17].tokenStr.Equals(")") && copyOfInitialTokens[18].tokenStr.Equals(")") && copyOfInitialTokens[19].tokenStr.Equals(")") && copyOfInitialTokens[0].looksLike.Equals("error") && copyOfInitialTokens[2].looksLike.Equals("error") && copyOfInitialTokens[6].looksLike.Equals("function") && copyOfInitialTokens[8].looksLike.Equals("argument") && copyOfInitialTokens[12].looksLike.Equals("argument") && copyOfInitialTokens[14].looksLike.Equals("argument"))
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("1+2+3+(4+5)+a+b");
		if (!expression.checkSyntax() && expression.checkLexSyntax())
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("1+2+3+(4+5)+a)+b");
		if (!expression.checkSyntax() && !expression.checkLexSyntax())
		{
			array[num3] = true;
		}
		num3++;
		string text = null;
		mXparser.removeBuiltinTokens("sin");
		mXparser.removeBuiltinTokens("sin");
		mXparser.removeBuiltinTokens("cos");
		mXparser.removeBuiltinTokens("sin");
		mXparser.removeBuiltinTokens("sin", "cos", text, "", "tg");
		mXparser.removeBuiltinTokens(text);
		mXparser.unremoveBuiltinTokens(text);
		mXparser.unremoveBuiltinTokens(text, "");
		mXparser.unremoveBuiltinTokens("sin", "tg");
		string[] builtinTokensToRemove = mXparser.getBuiltinTokensToRemove();
		mXparser.unremoveAllBuiltinTokens();
		string[] builtinTokensToRemove2 = mXparser.getBuiltinTokensToRemove();
		if (builtinTokensToRemove.Length == 1 && builtinTokensToRemove[0].Equals("cos") && builtinTokensToRemove2.Length == 0)
		{
			array[num3] = true;
		}
		string text2 = null;
		num3++;
		mXparser.modifyBuiltinToken("sin", "SIN");
		mXparser.modifyBuiltinToken("cos", "");
		mXparser.modifyBuiltinToken("tan", text2);
		mXparser.modifyBuiltinToken(text2, text2);
		mXparser.modifyBuiltinToken(text2, "TAN");
		mXparser.modifyBuiltinToken("tg", "TG", "NEW TG");
		mXparser.modifyBuiltinToken("", "TG", "NEW TG");
		mXparser.modifyBuiltinToken(text2, "TG", "NEW TG");
		mXparser.modifyBuiltinToken("sin", "TG", "NEW TG");
		mXparser.modifyBuiltinToken("cos", "COS", "NEW COS");
		mXparser.modifyBuiltinToken("cos", "COS1", "NEW COS1");
		string help = mXparser.getHelp("COS");
		string[,] builtinTokensToModify = mXparser.getBuiltinTokensToModify();
		mXparser.unmodifyBuiltinTokens("", text2, "SIN", "tg");
		string[,] builtinTokensToModify2 = mXparser.getBuiltinTokensToModify();
		mXparser.unmodifyAllBuiltinTokens();
		string[,] builtinTokensToModify3 = mXparser.getBuiltinTokensToModify();
		if (builtinTokensToModify.GetLength(0) == 3 && builtinTokensToModify.GetLength(1) == 3 && builtinTokensToModify2.GetLength(0) == 1 && builtinTokensToModify2.GetLength(1) == 3 && builtinTokensToModify3.GetLength(0) == 0 && builtinTokensToModify[0, 0].Equals("sin") && builtinTokensToModify[0, 1].Equals("SIN") && builtinTokensToModify[0, 2] == null && builtinTokensToModify[1, 0].Equals("tg") && builtinTokensToModify[1, 1].Equals("TG") && builtinTokensToModify[1, 2].Equals("NEW TG") && builtinTokensToModify[2, 0].Equals("cos") && builtinTokensToModify[2, 1].Equals("COS") && builtinTokensToModify[2, 2].Equals("NEW COS") && builtinTokensToModify2[0, 0].Equals("cos") && builtinTokensToModify2[0, 1].Equals("COS") && builtinTokensToModify2[0, 2].Equals("NEW COS") && help.Contains("COS(x)"))
		{
			array[num3] = true;
		}
		num3++;
		mXparser.setMaxAllowedRecursionDepth(100);
		int maxAllowedRecursionDepth = mXparser.getMaxAllowedRecursionDepth();
		mXparser.setMaxAllowedRecursionDepth(200);
		int maxAllowedRecursionDepth2 = mXparser.getMaxAllowedRecursionDepth();
		if (maxAllowedRecursionDepth == 100 && maxAllowedRecursionDepth2 == 200)
		{
			array[num3] = true;
		}
		num3++;
		mXparser.setToOverrideBuiltinTokens();
		bool flag5 = mXparser.checkIfsetToOverrideBuiltinTokens();
		mXparser.setNotToOverrideBuiltinTokens();
		bool flag6 = mXparser.checkIfsetToOverrideBuiltinTokens();
		mXparser.setToOverrideBuiltinTokens();
		bool flag7 = mXparser.checkIfsetToOverrideBuiltinTokens();
		mXparser.setNotToOverrideBuiltinTokens();
		bool flag8 = mXparser.checkIfsetToOverrideBuiltinTokens();
		if (flag5 && !flag6 && flag7 && !flag8)
		{
			array[num3] = true;
		}
		num3++;
		List<KeyWord> keyWords = mXparser.getKeyWords("sin ");
		if (keyWords.Count == 4 && keyWords[0].wordString.Equals("sin") && keyWords[1].wordString.Equals("asin") && keyWords[2].wordString.Equals("arsin") && keyWords[3].wordString.Equals("arcsin"))
		{
			array[num3] = true;
		}
		num3++;
		if (mXparser.getTokenTypeDescription(3).Equals("Binary Relation") && mXparser.getTokenTypeDescription(11).Equals("Bitwise Operator") && mXparser.getTokenTypeDescription(2).Equals("Boolean Operator") && mXparser.getTokenTypeDescription(8).Equals("Calculus Operator") && mXparser.getTokenTypeDescription(9).Equals("Constant Value") && mXparser.getTokenTypeDescription(4).Equals("Unary Function") && mXparser.getTokenTypeDescription(5).Equals("Binary Function") && mXparser.getTokenTypeDescription(6).Equals("3-args Function") && mXparser.getTokenTypeDescription(7).Equals("Variadic Function") && mXparser.getTokenTypeDescription(1).Equals("Operator") && mXparser.getTokenTypeDescription(20).Equals("Parser Symbol") && mXparser.getTokenTypeDescription(10).Equals("Random Variable") && mXparser.getTokenTypeDescription(12).Equals("Unit") && mXparser.getTokenTypeDescription(101).Equals("User defined argument") && mXparser.getTokenTypeDescription(104).Equals("User defined constant") && mXparser.getTokenTypeDescription(102).Equals("User defined recursive argument") && mXparser.getTokenTypeDescription(103).Equals("User defined function"))
		{
			array[num3] = true;
		}
		num3++;
		if (NumberTheory.convOthBase2Decimal("11", 2) == 3.0 && NumberTheory.convOthBase2Decimal("011", 2) == 3.0 && NumberTheory.convOthBase2Decimal("000011", 2) == 3.0 && NumberTheory.convOthBase2Decimal("12", 3) == 5.0 && NumberTheory.convOthBase2Decimal("012", 3) == 5.0 && NumberTheory.convOthBase2Decimal("0012", 3) == 5.0 && NumberTheory.convOthBase2Decimal("123", 4) == 27.0 && NumberTheory.convOthBase2Decimal("0123", 4) == 27.0 && NumberTheory.convOthBase2Decimal("00123", 4) == 27.0 && NumberTheory.convOthBase2Decimal("1234", 5) == 194.0 && NumberTheory.convOthBase2Decimal("01234", 5) == 194.0 && NumberTheory.convOthBase2Decimal("001234", 5) == 194.0 && NumberTheory.convOthBase2Decimal("12345", 6) == 1865.0 && NumberTheory.convOthBase2Decimal("012345", 6) == 1865.0 && NumberTheory.convOthBase2Decimal("0012345", 6) == 1865.0 && NumberTheory.convOthBase2Decimal("123456", 7) == 22875.0 && NumberTheory.convOthBase2Decimal("0123456", 7) == 22875.0 && NumberTheory.convOthBase2Decimal("00123456", 7) == 22875.0 && NumberTheory.convOthBase2Decimal("1234567", 8) == 342391.0 && NumberTheory.convOthBase2Decimal("01234567", 8) == 342391.0 && NumberTheory.convOthBase2Decimal("01234567", 8) == 342391.0 && NumberTheory.convOthBase2Decimal("12345678", 9) == 6053444.0 && NumberTheory.convOthBase2Decimal("012345678", 9) == 6053444.0 && NumberTheory.convOthBase2Decimal("0012345678", 9) == 6053444.0 && NumberTheory.convOthBase2Decimal("123456789", 10) == 123456789.0 && NumberTheory.convOthBase2Decimal("0123456789", 10) == 123456789.0 && NumberTheory.convOthBase2Decimal("00123456789", 10) == 123456789.0 && NumberTheory.convOthBase2Decimal("123456789A", 11) == 2853116705.0 && NumberTheory.convOthBase2Decimal("0123456789A", 11) == 2853116705.0 && NumberTheory.convOthBase2Decimal("00123456789A", 11) == 2853116705.0 && NumberTheory.convOthBase2Decimal("123456789Ab", 12) == 73686780563.0 && NumberTheory.convOthBase2Decimal("0123456789Ab", 12) == 73686780563.0 && NumberTheory.convOthBase2Decimal("00123456789Ab", 12) == 73686780563.0 && NumberTheory.convOthBase2Decimal("123456789AbC", 13) == 2103299351334.0 && NumberTheory.convOthBase2Decimal("0123456789AbC", 13) == 2103299351334.0 && NumberTheory.convOthBase2Decimal("00123456789AbC", 13) == 2103299351334.0 && NumberTheory.convOthBase2Decimal("123456789AbCd", 14) == 65751519677857.0 && NumberTheory.convOthBase2Decimal("0123456789AbCd", 14) == 65751519677857.0 && NumberTheory.convOthBase2Decimal("00123456789AbCd", 14) == 65751519677857.0)
		{
			array[num3] = true;
		}
		num3++;
		array[num3] = true;
		for (int num4 = -fractionIterations; num4 < fractionIterations; num4++)
		{
			for (int num5 = 1; num5 <= 36; num5++)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return -1;
				}
				if (NumberTheory.convOthBase2Decimal(NumberTheory.convDecimal2OthBase(num4, num5), num5) != (double)num4)
				{
					array[num3] = false;
					break;
				}
			}
		}
		num3++;
		char c2 = NumberTheory.digitChar(-1);
		char c3 = NumberTheory.digitChar(37);
		int num6 = NumberTheory.digitIndex('№');
		double num7 = NumberTheory.convOthBase2Decimal("", 1);
		double num8 = NumberTheory.convOthBase2Decimal("1101", 0);
		double num9 = NumberTheory.convOthBase2Decimal("1101", 37);
		double num10 = NumberTheory.convOthBase2Decimal(null, 3);
		double num11 = NumberTheory.convOthBase2Decimal("", 3);
		double num12 = NumberTheory.convOthBase2Decimal("1234", 4);
		string text3 = NumberTheory.convDecimal2OthBase(double.NaN, 2);
		string text4 = NumberTheory.convDecimal2OthBase(2.0, 0);
		string text5 = NumberTheory.convDecimal2OthBase(2.0, 37);
		if (c2 == '?' && c3 == '?' && num6 == -1 && num7 == 0.0 && double.IsNaN(num8) && double.IsNaN(num9) && double.IsNaN(num10) && double.IsNaN(num11) && double.IsNaN(num12) && text3.Equals("NaN") && text4.Equals("NaN") && text5.Equals("NaN"))
		{
			array[num3] = true;
		}
		num3++;
		array[num3] = true;
		for (int num13 = -fractionIterations; num13 < fractionIterations; num13++)
		{
			for (int num14 = 1; num14 <= 36; num14++)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return -1;
				}
				if (NumberTheory.convOthBase2Decimal(NumberTheory.convDecimal2OthBase(num13, num14, 1)) != (double)num13)
				{
					array[num3] = false;
					break;
				}
			}
		}
		num3++;
		array[num3] = true;
		for (int num15 = -fractionIterations; num15 < fractionIterations; num15++)
		{
			for (int num16 = 1; num16 <= 36; num16++)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return -1;
				}
				if (NumberTheory.convOthBase2Decimal(NumberTheory.convDecimal2OthBase(num15, num16, 2)) != (double)num15)
				{
					array[num3] = false;
					break;
				}
			}
		}
		num3++;
		array[num3] = true;
		for (int num17 = -fractionIterations; num17 < fractionIterations; num17++)
		{
			for (int num18 = 1; num18 <= 36; num18++)
			{
				if (mXparser.isCurrentCalculationCancelled())
				{
					return -1;
				}
				if (NumberTheory.convOthBase2Decimal(NumberTheory.convDecimal2OthBase(num17, num18, 0), num18) != (double)num17)
				{
					array[num3] = false;
					break;
				}
			}
		}
		num3++;
		if (NumberTheory.getNumeralSystemBase("h.1234567890aBcDeF") == 16 && NumberTheory.getNumeralSystemBase("o.12345670") == 8 && NumberTheory.getNumeralSystemBase("b.101010") == 2 && NumberTheory.getNumeralSystemBase("b1.") == 1 && NumberTheory.getNumeralSystemBase("b2.01") == 2 && NumberTheory.getNumeralSystemBase("b3.012") == 3 && NumberTheory.getNumeralSystemBase("b4.0123") == 4 && NumberTheory.getNumeralSystemBase("b5.01234") == 5 && NumberTheory.getNumeralSystemBase("b6.012345") == 6 && NumberTheory.getNumeralSystemBase("b7.0123456") == 7 && NumberTheory.getNumeralSystemBase("b8.01234567") == 8 && NumberTheory.getNumeralSystemBase("b9.012345678") == 9 && NumberTheory.getNumeralSystemBase("b10.0123456789") == 10 && NumberTheory.getNumeralSystemBase("b11.0123456789a") == 11 && NumberTheory.getNumeralSystemBase("b12.0123456789ab") == 12 && NumberTheory.getNumeralSystemBase("b13.0123456789abc") == 13 && NumberTheory.getNumeralSystemBase("b14.0123456789abcd") == 14 && NumberTheory.getNumeralSystemBase("b15.0123456789abcde") == 15 && NumberTheory.getNumeralSystemBase("b16.0123456789abcdef") == 16 && NumberTheory.getNumeralSystemBase("b16.0123456789abcdef") == 16 && NumberTheory.getNumeralSystemBase("b17.0123456789abcdefg") == 17 && NumberTheory.getNumeralSystemBase("b18.0123456789abcdefgh") == 18 && NumberTheory.getNumeralSystemBase("b19.0123456789abcdefghi") == 19 && NumberTheory.getNumeralSystemBase("b20.0123456789abcdefghij") == 20 && NumberTheory.getNumeralSystemBase("b21.0123456789abcdefghijk") == 21 && NumberTheory.getNumeralSystemBase("b22.0123456789abcdefghijkl") == 22 && NumberTheory.getNumeralSystemBase("b23.0123456789abcdefghijklm") == 23 && NumberTheory.getNumeralSystemBase("b24.0123456789abcdefghijklmn") == 24 && NumberTheory.getNumeralSystemBase("b25.0123456789abcdefghijklmno") == 25 && NumberTheory.getNumeralSystemBase("b26.0123456789abcdefghijklmnop") == 26 && NumberTheory.getNumeralSystemBase("b27.0123456789abcdefghijklmnopq") == 27 && NumberTheory.getNumeralSystemBase("b28.0123456789abcdefghijklmnopqr") == 28 && NumberTheory.getNumeralSystemBase("b29.0123456789abcdefghijklmnopqrs") == 29 && NumberTheory.getNumeralSystemBase("b30.0123456789abcdefghijklmnopqrst") == 30 && NumberTheory.getNumeralSystemBase("b31.0123456789abcdefghijklmnopqrstu") == 31 && NumberTheory.getNumeralSystemBase("b32.0123456789abcdefghijklmnopqrstuv") == 32 && NumberTheory.getNumeralSystemBase("b33.0123456789abcdefghijklmnopqrstuvw") == 33 && NumberTheory.getNumeralSystemBase("b34.0123456789abcdefghijklmnopqrstuvwx") == 34 && NumberTheory.getNumeralSystemBase("b35.0123456789abcdefghijklmnopqrstuvwxy") == 35 && NumberTheory.getNumeralSystemBase("b36.0123456789abcdefghijklmnopqrstuvwxyz") == 36 && NumberTheory.getNumeralSystemBase("H.001234567890aBcDeF") == 16 && NumberTheory.getNumeralSystemBase("O.0012345670") == 8 && NumberTheory.getNumeralSystemBase("B.000101010") == 2 && NumberTheory.getNumeralSystemBase("B1.111") == 1 && NumberTheory.getNumeralSystemBase("B2.0101") == 2 && NumberTheory.getNumeralSystemBase("B3.0012") == 3 && NumberTheory.getNumeralSystemBase("B4.00123") == 4 && NumberTheory.getNumeralSystemBase("B5.001234") == 5 && NumberTheory.getNumeralSystemBase("B6.0012345") == 6 && NumberTheory.getNumeralSystemBase("B7.00123456") == 7 && NumberTheory.getNumeralSystemBase("B8.001234567") == 8 && NumberTheory.getNumeralSystemBase("B9.0012345678") == 9 && NumberTheory.getNumeralSystemBase("B10.00123456789") == 10 && NumberTheory.getNumeralSystemBase("B11.00123456789A") == 11 && NumberTheory.getNumeralSystemBase("B12.00123456789AB") == 12 && NumberTheory.getNumeralSystemBase("B13.00123456789ABC") == 13 && NumberTheory.getNumeralSystemBase("B14.00123456789ABCD") == 14 && NumberTheory.getNumeralSystemBase("B15.00123456789ABCDE") == 15 && NumberTheory.getNumeralSystemBase("B16.00123456789ABCDEF") == 16 && NumberTheory.getNumeralSystemBase("B16.00123456789ABCDEF") == 16 && NumberTheory.getNumeralSystemBase("B17.00123456789ABCDEFG") == 17 && NumberTheory.getNumeralSystemBase("B18.00123456789ABCDEFGH") == 18 && NumberTheory.getNumeralSystemBase("B19.00123456789ABCDEFGI") == 19 && NumberTheory.getNumeralSystemBase("B20.00123456789ABCDEFGIJ") == 20 && NumberTheory.getNumeralSystemBase("B21.00123456789ABCDEFGIJK") == 21 && NumberTheory.getNumeralSystemBase("B22.00123456789ABCDEFGIJKL") == 22 && NumberTheory.getNumeralSystemBase("B23.00123456789ABCDEFGIJKLM") == 23 && NumberTheory.getNumeralSystemBase("B24.00123456789ABCDEFGIJKLMN") == 24 && NumberTheory.getNumeralSystemBase("B25.00123456789ABCDEFGIJKLMNO") == 25 && NumberTheory.getNumeralSystemBase("B26.00123456789ABCDEFGIJKLMNOP") == 26 && NumberTheory.getNumeralSystemBase("B27.00123456789ABCDEFGIJKLMNOPQ") == 27 && NumberTheory.getNumeralSystemBase("B28.00123456789ABCDEFGIJKLMNOPQR") == 28 && NumberTheory.getNumeralSystemBase("B29.00123456789ABCDEFGIJKLMNOPQRS") == 29 && NumberTheory.getNumeralSystemBase("B30.00123456789ABCDEFGIJKLMNOPQRST") == 30 && NumberTheory.getNumeralSystemBase("B31.00123456789ABCDEFGIJKLMNOPQRSTU") == 31 && NumberTheory.getNumeralSystemBase("B32.00123456789ABCDEFGIJKLMNOPQRSTUV") == 32 && NumberTheory.getNumeralSystemBase("B33.00123456789ABCDEFGIJKLMNOPQRSTUVW") == 33 && NumberTheory.getNumeralSystemBase("B34.00123456789ABCDEFGIJKLMNOPQRSTUVWX") == 34 && NumberTheory.getNumeralSystemBase("B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY") == 35 && NumberTheory.getNumeralSystemBase("B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ") == 36 && NumberTheory.getNumeralSystemBase("-h.1234567890aBcDeF") == 16 && NumberTheory.getNumeralSystemBase("-o.12345670") == 8 && NumberTheory.getNumeralSystemBase("-b.101010") == 2 && NumberTheory.getNumeralSystemBase("-b1.") == 1 && NumberTheory.getNumeralSystemBase("-b2.01") == 2 && NumberTheory.getNumeralSystemBase("-b3.012") == 3 && NumberTheory.getNumeralSystemBase("-b4.0123") == 4 && NumberTheory.getNumeralSystemBase("-b5.01234") == 5 && NumberTheory.getNumeralSystemBase("-b6.012345") == 6 && NumberTheory.getNumeralSystemBase("-b7.0123456") == 7 && NumberTheory.getNumeralSystemBase("-b8.01234567") == 8 && NumberTheory.getNumeralSystemBase("-b9.012345678") == 9 && NumberTheory.getNumeralSystemBase("-b10.0123456789") == 10 && NumberTheory.getNumeralSystemBase("-b11.0123456789a") == 11 && NumberTheory.getNumeralSystemBase("-b12.0123456789ab") == 12 && NumberTheory.getNumeralSystemBase("-b13.0123456789abc") == 13 && NumberTheory.getNumeralSystemBase("-b14.0123456789abcd") == 14 && NumberTheory.getNumeralSystemBase("-b15.0123456789abcde") == 15 && NumberTheory.getNumeralSystemBase("-b16.0123456789abcdef") == 16 && NumberTheory.getNumeralSystemBase("-b16.0123456789abcdef") == 16 && NumberTheory.getNumeralSystemBase("-b17.0123456789abcdefg") == 17 && NumberTheory.getNumeralSystemBase("-b18.0123456789abcdefgh") == 18 && NumberTheory.getNumeralSystemBase("-b19.0123456789abcdefghi") == 19 && NumberTheory.getNumeralSystemBase("-b20.0123456789abcdefghij") == 20 && NumberTheory.getNumeralSystemBase("-b21.0123456789abcdefghijk") == 21 && NumberTheory.getNumeralSystemBase("-b22.0123456789abcdefghijkl") == 22 && NumberTheory.getNumeralSystemBase("-b23.0123456789abcdefghijklm") == 23 && NumberTheory.getNumeralSystemBase("-b24.0123456789abcdefghijklmn") == 24 && NumberTheory.getNumeralSystemBase("-b25.0123456789abcdefghijklmno") == 25 && NumberTheory.getNumeralSystemBase("-b26.0123456789abcdefghijklmnop") == 26 && NumberTheory.getNumeralSystemBase("-b27.0123456789abcdefghijklmnopq") == 27 && NumberTheory.getNumeralSystemBase("-b28.0123456789abcdefghijklmnopqr") == 28 && NumberTheory.getNumeralSystemBase("-b29.0123456789abcdefghijklmnopqrs") == 29 && NumberTheory.getNumeralSystemBase("-b30.0123456789abcdefghijklmnopqrst") == 30 && NumberTheory.getNumeralSystemBase("-b31.0123456789abcdefghijklmnopqrstu") == 31 && NumberTheory.getNumeralSystemBase("-b32.0123456789abcdefghijklmnopqrstuv") == 32 && NumberTheory.getNumeralSystemBase("-b33.0123456789abcdefghijklmnopqrstuvw") == 33 && NumberTheory.getNumeralSystemBase("-b34.0123456789abcdefghijklmnopqrstuvwx") == 34 && NumberTheory.getNumeralSystemBase("-b35.0123456789abcdefghijklmnopqrstuvwxy") == 35 && NumberTheory.getNumeralSystemBase("-b36.0123456789abcdefghijklmnopqrstuvwxyz") == 36 && NumberTheory.getNumeralSystemBase("-H.001234567890aBcDeF") == 16 && NumberTheory.getNumeralSystemBase("-O.0012345670") == 8 && NumberTheory.getNumeralSystemBase("-B.000101010") == 2 && NumberTheory.getNumeralSystemBase("-B1.111") == 1 && NumberTheory.getNumeralSystemBase("-B2.0101") == 2 && NumberTheory.getNumeralSystemBase("-B3.0012") == 3 && NumberTheory.getNumeralSystemBase("-B4.00123") == 4 && NumberTheory.getNumeralSystemBase("-B5.001234") == 5 && NumberTheory.getNumeralSystemBase("-B6.0012345") == 6 && NumberTheory.getNumeralSystemBase("-B7.00123456") == 7 && NumberTheory.getNumeralSystemBase("-B8.001234567") == 8 && NumberTheory.getNumeralSystemBase("-B9.0012345678") == 9 && NumberTheory.getNumeralSystemBase("-B10.00123456789") == 10 && NumberTheory.getNumeralSystemBase("-B11.00123456789A") == 11 && NumberTheory.getNumeralSystemBase("-B12.00123456789AB") == 12 && NumberTheory.getNumeralSystemBase("-B13.00123456789ABC") == 13 && NumberTheory.getNumeralSystemBase("-B14.00123456789ABCD") == 14 && NumberTheory.getNumeralSystemBase("-B15.00123456789ABCDE") == 15 && NumberTheory.getNumeralSystemBase("-B16.00123456789ABCDEF") == 16 && NumberTheory.getNumeralSystemBase("-B16.00123456789ABCDEF") == 16 && NumberTheory.getNumeralSystemBase("-B17.00123456789ABCDEFG") == 17 && NumberTheory.getNumeralSystemBase("-B18.00123456789ABCDEFGH") == 18 && NumberTheory.getNumeralSystemBase("-B19.00123456789ABCDEFGI") == 19 && NumberTheory.getNumeralSystemBase("-B20.00123456789ABCDEFGIJ") == 20 && NumberTheory.getNumeralSystemBase("-B21.00123456789ABCDEFGIJK") == 21 && NumberTheory.getNumeralSystemBase("-B22.00123456789ABCDEFGIJKL") == 22 && NumberTheory.getNumeralSystemBase("-B23.00123456789ABCDEFGIJKLM") == 23 && NumberTheory.getNumeralSystemBase("-B24.00123456789ABCDEFGIJKLMN") == 24 && NumberTheory.getNumeralSystemBase("-B25.00123456789ABCDEFGIJKLMNO") == 25 && NumberTheory.getNumeralSystemBase("-B26.00123456789ABCDEFGIJKLMNOP") == 26 && NumberTheory.getNumeralSystemBase("-B27.00123456789ABCDEFGIJKLMNOPQ") == 27 && NumberTheory.getNumeralSystemBase("-B28.00123456789ABCDEFGIJKLMNOPQR") == 28 && NumberTheory.getNumeralSystemBase("-B29.00123456789ABCDEFGIJKLMNOPQRS") == 29 && NumberTheory.getNumeralSystemBase("-B30.00123456789ABCDEFGIJKLMNOPQRST") == 30 && NumberTheory.getNumeralSystemBase("-B31.00123456789ABCDEFGIJKLMNOPQRSTU") == 31 && NumberTheory.getNumeralSystemBase("-B32.00123456789ABCDEFGIJKLMNOPQRSTUV") == 32 && NumberTheory.getNumeralSystemBase("-B33.00123456789ABCDEFGIJKLMNOPQRSTUVW") == 33 && NumberTheory.getNumeralSystemBase("-B34.00123456789ABCDEFGIJKLMNOPQRSTUVWX") == 34 && NumberTheory.getNumeralSystemBase("-B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY") == 35 && NumberTheory.getNumeralSystemBase("-B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ") == 36 && NumberTheory.getNumeralSystemBase("+h.1234567890aBcDeF") == 16 && NumberTheory.getNumeralSystemBase("+o.12345670") == 8 && NumberTheory.getNumeralSystemBase("+b.101010") == 2 && NumberTheory.getNumeralSystemBase("+b1.") == 1 && NumberTheory.getNumeralSystemBase("+b2.01") == 2 && NumberTheory.getNumeralSystemBase("+b3.012") == 3 && NumberTheory.getNumeralSystemBase("+b4.0123") == 4 && NumberTheory.getNumeralSystemBase("+b5.01234") == 5 && NumberTheory.getNumeralSystemBase("+b6.012345") == 6 && NumberTheory.getNumeralSystemBase("+b7.0123456") == 7 && NumberTheory.getNumeralSystemBase("+b8.01234567") == 8 && NumberTheory.getNumeralSystemBase("+b9.012345678") == 9 && NumberTheory.getNumeralSystemBase("+b10.0123456789") == 10 && NumberTheory.getNumeralSystemBase("+b11.0123456789a") == 11 && NumberTheory.getNumeralSystemBase("+b12.0123456789ab") == 12 && NumberTheory.getNumeralSystemBase("+b13.0123456789abc") == 13 && NumberTheory.getNumeralSystemBase("+b14.0123456789abcd") == 14 && NumberTheory.getNumeralSystemBase("+b15.0123456789abcde") == 15 && NumberTheory.getNumeralSystemBase("+b16.0123456789abcdef") == 16 && NumberTheory.getNumeralSystemBase("+b16.0123456789abcdef") == 16 && NumberTheory.getNumeralSystemBase("+b17.0123456789abcdefg") == 17 && NumberTheory.getNumeralSystemBase("+b18.0123456789abcdefgh") == 18 && NumberTheory.getNumeralSystemBase("+b19.0123456789abcdefghi") == 19 && NumberTheory.getNumeralSystemBase("+b20.0123456789abcdefghij") == 20 && NumberTheory.getNumeralSystemBase("+b21.0123456789abcdefghijk") == 21 && NumberTheory.getNumeralSystemBase("+b22.0123456789abcdefghijkl") == 22 && NumberTheory.getNumeralSystemBase("+b23.0123456789abcdefghijklm") == 23 && NumberTheory.getNumeralSystemBase("+b24.0123456789abcdefghijklmn") == 24 && NumberTheory.getNumeralSystemBase("+b25.0123456789abcdefghijklmno") == 25 && NumberTheory.getNumeralSystemBase("+b26.0123456789abcdefghijklmnop") == 26 && NumberTheory.getNumeralSystemBase("+b27.0123456789abcdefghijklmnopq") == 27 && NumberTheory.getNumeralSystemBase("+b28.0123456789abcdefghijklmnopqr") == 28 && NumberTheory.getNumeralSystemBase("+b29.0123456789abcdefghijklmnopqrs") == 29 && NumberTheory.getNumeralSystemBase("+b30.0123456789abcdefghijklmnopqrst") == 30 && NumberTheory.getNumeralSystemBase("+b31.0123456789abcdefghijklmnopqrstu") == 31 && NumberTheory.getNumeralSystemBase("+b32.0123456789abcdefghijklmnopqrstuv") == 32 && NumberTheory.getNumeralSystemBase("+b33.0123456789abcdefghijklmnopqrstuvw") == 33 && NumberTheory.getNumeralSystemBase("+b34.0123456789abcdefghijklmnopqrstuvwx") == 34 && NumberTheory.getNumeralSystemBase("+b35.0123456789abcdefghijklmnopqrstuvwxy") == 35 && NumberTheory.getNumeralSystemBase("+b36.0123456789abcdefghijklmnopqrstuvwxyz") == 36 && NumberTheory.getNumeralSystemBase("+H.001234567890aBcDeF") == 16 && NumberTheory.getNumeralSystemBase("+O.0012345670") == 8 && NumberTheory.getNumeralSystemBase("+B.000101010") == 2 && NumberTheory.getNumeralSystemBase("+B1.111") == 1 && NumberTheory.getNumeralSystemBase("+B2.0101") == 2 && NumberTheory.getNumeralSystemBase("+B3.0012") == 3 && NumberTheory.getNumeralSystemBase("+B4.00123") == 4 && NumberTheory.getNumeralSystemBase("+B5.001234") == 5 && NumberTheory.getNumeralSystemBase("+B6.0012345") == 6 && NumberTheory.getNumeralSystemBase("+B7.00123456") == 7 && NumberTheory.getNumeralSystemBase("+B8.001234567") == 8 && NumberTheory.getNumeralSystemBase("+B9.0012345678") == 9 && NumberTheory.getNumeralSystemBase("+B10.00123456789") == 10 && NumberTheory.getNumeralSystemBase("+B11.00123456789A") == 11 && NumberTheory.getNumeralSystemBase("+B12.00123456789AB") == 12 && NumberTheory.getNumeralSystemBase("+B13.00123456789ABC") == 13 && NumberTheory.getNumeralSystemBase("+B14.00123456789ABCD") == 14 && NumberTheory.getNumeralSystemBase("+B15.00123456789ABCDE") == 15 && NumberTheory.getNumeralSystemBase("+B16.00123456789ABCDEF") == 16 && NumberTheory.getNumeralSystemBase("+B16.00123456789ABCDEF") == 16 && NumberTheory.getNumeralSystemBase("+B17.00123456789ABCDEFG") == 17 && NumberTheory.getNumeralSystemBase("+B18.00123456789ABCDEFGH") == 18 && NumberTheory.getNumeralSystemBase("+B19.00123456789ABCDEFGI") == 19 && NumberTheory.getNumeralSystemBase("+B20.00123456789ABCDEFGIJ") == 20 && NumberTheory.getNumeralSystemBase("+B21.00123456789ABCDEFGIJK") == 21 && NumberTheory.getNumeralSystemBase("+B22.00123456789ABCDEFGIJKL") == 22 && NumberTheory.getNumeralSystemBase("+B23.00123456789ABCDEFGIJKLM") == 23 && NumberTheory.getNumeralSystemBase("+B24.00123456789ABCDEFGIJKLMN") == 24 && NumberTheory.getNumeralSystemBase("+B25.00123456789ABCDEFGIJKLMNO") == 25 && NumberTheory.getNumeralSystemBase("+B26.00123456789ABCDEFGIJKLMNOP") == 26 && NumberTheory.getNumeralSystemBase("+B27.00123456789ABCDEFGIJKLMNOPQ") == 27 && NumberTheory.getNumeralSystemBase("+B28.00123456789ABCDEFGIJKLMNOPQR") == 28 && NumberTheory.getNumeralSystemBase("+B29.00123456789ABCDEFGIJKLMNOPQRS") == 29 && NumberTheory.getNumeralSystemBase("+B30.00123456789ABCDEFGIJKLMNOPQRST") == 30 && NumberTheory.getNumeralSystemBase("+B31.00123456789ABCDEFGIJKLMNOPQRSTU") == 31 && NumberTheory.getNumeralSystemBase("+B32.00123456789ABCDEFGIJKLMNOPQRSTUV") == 32 && NumberTheory.getNumeralSystemBase("+B33.00123456789ABCDEFGIJKLMNOPQRSTUVW") == 33 && NumberTheory.getNumeralSystemBase("+B34.00123456789ABCDEFGIJKLMNOPQRSTUVWX") == 34 && NumberTheory.getNumeralSystemBase("+B35.00123456789ABCDEFGIJKLMNOPQRSTUVWXY") == 35 && NumberTheory.getNumeralSystemBase("+B36.00123456789ABCDEFGIJKLMNOPQRSTUVWXYZ") == 36)
		{
			array[num3] = true;
		}
		num3++;
		if (NumberTheory.convOthBase2Decimal("b1.") == 0.0 && NumberTheory.convOthBase2Decimal("b1.111") == 3.0 && NumberTheory.convOthBase2Decimal("b2.101") == 5.0 && NumberTheory.convOthBase2Decimal("b3.121") == 16.0 && NumberTheory.convOthBase2Decimal("b4.123") == 27.0 && NumberTheory.convOthBase2Decimal("b5.341") == 96.0 && NumberTheory.convOthBase2Decimal("b6.352") == 140.0 && NumberTheory.convOthBase2Decimal("b7.256") == 139.0 && NumberTheory.convOthBase2Decimal("b8.376") == 254.0 && NumberTheory.convOthBase2Decimal("o.376") == 254.0 && NumberTheory.convOthBase2Decimal("b.101") == 5.0 && NumberTheory.convOthBase2Decimal("b9.821") == 667.0 && NumberTheory.convOthBase2Decimal("b10.394") == 394.0 && NumberTheory.convOthBase2Decimal("b11.3A7") == 480.0 && NumberTheory.convOthBase2Decimal("b12.A5B") == 1511.0 && NumberTheory.convOthBase2Decimal("b13.ACB") == 1857.0 && NumberTheory.convOthBase2Decimal("b14.2AD") == 545.0 && NumberTheory.convOthBase2Decimal("b15.BE4") == 2689.0 && NumberTheory.convOthBase2Decimal("b16.FA2") == 4002.0 && NumberTheory.convOthBase2Decimal("h.FA2") == 4002.0 && NumberTheory.convOthBase2Decimal("b17.AG6") == 3168.0 && NumberTheory.convOthBase2Decimal("b18.FGH") == 5165.0 && NumberTheory.convOthBase2Decimal("b19.2I3") == 1067.0 && NumberTheory.convOthBase2Decimal("b20.9CJ") == 3859.0 && NumberTheory.convOthBase2Decimal("b21.K5F") == 8940.0 && NumberTheory.convOthBase2Decimal("b22.FL5") == 7727.0 && NumberTheory.convOthBase2Decimal("b23.1AM") == 781.0 && NumberTheory.convOthBase2Decimal("b24.5ND") == 3445.0 && NumberTheory.convOthBase2Decimal("b25.5ND5C") == 2320762.0 && NumberTheory.convOthBase2Decimal("b26.3KPB5") == 1739639.0 && NumberTheory.convOthBase2Decimal("b27.IQH67") == 10090258.0 && NumberTheory.convOthBase2Decimal("b28.RKHB2") == 17048390.0 && NumberTheory.convOthBase2Decimal("b29.8BIFS") == 5942128.0 && NumberTheory.convOthBase2Decimal("b30.2TGJB") == 2417981.0 && NumberTheory.convOthBase2Decimal("b31.6PUC0") == 6315103.0 && NumberTheory.convOthBase2Decimal("b32.C0PV0") == 12609504.0 && NumberTheory.convOthBase2Decimal("b33.V000W") == 36763583.0 && NumberTheory.convOthBase2Decimal("b34.NP2XW") == 31721794.0 && NumberTheory.convOthBase2Decimal("b35.120Y0") == 1587565.0 && NumberTheory.convOthBase2Decimal("b36.ZZZZZ") == 60466175.0 && NumberTheory.convOthBase2Decimal("B1.") == 0.0 && NumberTheory.convOthBase2Decimal("B1.111") == 3.0 && NumberTheory.convOthBase2Decimal("B2.00101") == 5.0 && NumberTheory.convOthBase2Decimal("B3.00121") == 16.0 && NumberTheory.convOthBase2Decimal("B4.00123") == 27.0 && NumberTheory.convOthBase2Decimal("B5.00341") == 96.0 && NumberTheory.convOthBase2Decimal("B6.00352") == 140.0 && NumberTheory.convOthBase2Decimal("B7.00256") == 139.0 && NumberTheory.convOthBase2Decimal("B8.00376") == 254.0 && NumberTheory.convOthBase2Decimal("O.00376") == 254.0 && NumberTheory.convOthBase2Decimal("B.00101") == 5.0 && NumberTheory.convOthBase2Decimal("B9.00821") == 667.0 && NumberTheory.convOthBase2Decimal("B10.00394") == 394.0 && NumberTheory.convOthBase2Decimal("B11.003a7") == 480.0 && NumberTheory.convOthBase2Decimal("B12.00a5b") == 1511.0 && NumberTheory.convOthBase2Decimal("B13.00acb") == 1857.0 && NumberTheory.convOthBase2Decimal("B14.002ad") == 545.0 && NumberTheory.convOthBase2Decimal("B15.00be4") == 2689.0 && NumberTheory.convOthBase2Decimal("B16.00fa2") == 4002.0 && NumberTheory.convOthBase2Decimal("H.00fa2") == 4002.0 && NumberTheory.convOthBase2Decimal("B17.00ag6") == 3168.0 && NumberTheory.convOthBase2Decimal("B18.00fgh") == 5165.0 && NumberTheory.convOthBase2Decimal("B19.002i3") == 1067.0 && NumberTheory.convOthBase2Decimal("B20.009cj") == 3859.0 && NumberTheory.convOthBase2Decimal("B21.00k5f") == 8940.0 && NumberTheory.convOthBase2Decimal("B22.00fl5") == 7727.0 && NumberTheory.convOthBase2Decimal("B23.001am") == 781.0 && NumberTheory.convOthBase2Decimal("B24.005nd") == 3445.0 && NumberTheory.convOthBase2Decimal("B25.005nd5c") == 2320762.0 && NumberTheory.convOthBase2Decimal("B26.003kpb5") == 1739639.0 && NumberTheory.convOthBase2Decimal("B27.00iqh67") == 10090258.0 && NumberTheory.convOthBase2Decimal("B28.00rkhb2") == 17048390.0 && NumberTheory.convOthBase2Decimal("B29.008bifs") == 5942128.0 && NumberTheory.convOthBase2Decimal("B30.002tgjb") == 2417981.0 && NumberTheory.convOthBase2Decimal("B31.006puc0") == 6315103.0 && NumberTheory.convOthBase2Decimal("B32.00c0pv0") == 12609504.0 && NumberTheory.convOthBase2Decimal("B33.00v000w") == 36763583.0 && NumberTheory.convOthBase2Decimal("B34.00np2xw") == 31721794.0 && NumberTheory.convOthBase2Decimal("B35.00120y0") == 1587565.0 && NumberTheory.convOthBase2Decimal("B36.00zzzzz") == 60466175.0 && NumberTheory.convOthBase2Decimal("+b1.") == 0.0 && NumberTheory.convOthBase2Decimal("+b1.111") == 3.0 && NumberTheory.convOthBase2Decimal("+b2.101") == 5.0 && NumberTheory.convOthBase2Decimal("+b3.121") == 16.0 && NumberTheory.convOthBase2Decimal("+b4.123") == 27.0 && NumberTheory.convOthBase2Decimal("+b5.341") == 96.0 && NumberTheory.convOthBase2Decimal("+b6.352") == 140.0 && NumberTheory.convOthBase2Decimal("+b7.256") == 139.0 && NumberTheory.convOthBase2Decimal("+b8.376") == 254.0 && NumberTheory.convOthBase2Decimal("+o.376") == 254.0 && NumberTheory.convOthBase2Decimal("+b.101") == 5.0 && NumberTheory.convOthBase2Decimal("+b9.821") == 667.0 && NumberTheory.convOthBase2Decimal("+b10.394") == 394.0 && NumberTheory.convOthBase2Decimal("+b11.3A7") == 480.0 && NumberTheory.convOthBase2Decimal("+b12.A5B") == 1511.0 && NumberTheory.convOthBase2Decimal("+b13.ACB") == 1857.0 && NumberTheory.convOthBase2Decimal("+b14.2AD") == 545.0 && NumberTheory.convOthBase2Decimal("+b15.BE4") == 2689.0 && NumberTheory.convOthBase2Decimal("+b16.FA2") == 4002.0 && NumberTheory.convOthBase2Decimal("+h.FA2") == 4002.0 && NumberTheory.convOthBase2Decimal("+b17.AG6") == 3168.0 && NumberTheory.convOthBase2Decimal("+b18.FGH") == 5165.0 && NumberTheory.convOthBase2Decimal("+b19.2I3") == 1067.0 && NumberTheory.convOthBase2Decimal("+b20.9CJ") == 3859.0 && NumberTheory.convOthBase2Decimal("+b21.K5F") == 8940.0 && NumberTheory.convOthBase2Decimal("+b22.FL5") == 7727.0 && NumberTheory.convOthBase2Decimal("+b23.1AM") == 781.0 && NumberTheory.convOthBase2Decimal("+b24.5ND") == 3445.0 && NumberTheory.convOthBase2Decimal("+b25.5ND5C") == 2320762.0 && NumberTheory.convOthBase2Decimal("+b26.3KPB5") == 1739639.0 && NumberTheory.convOthBase2Decimal("+b27.IQH67") == 10090258.0 && NumberTheory.convOthBase2Decimal("+b28.RKHB2") == 17048390.0 && NumberTheory.convOthBase2Decimal("+b29.8BIFS") == 5942128.0 && NumberTheory.convOthBase2Decimal("+b30.2TGJB") == 2417981.0 && NumberTheory.convOthBase2Decimal("+b31.6PUC0") == 6315103.0 && NumberTheory.convOthBase2Decimal("+b32.C0PV0") == 12609504.0 && NumberTheory.convOthBase2Decimal("+b33.V000W") == 36763583.0 && NumberTheory.convOthBase2Decimal("+b34.NP2XW") == 31721794.0 && NumberTheory.convOthBase2Decimal("+b35.120Y0") == 1587565.0 && NumberTheory.convOthBase2Decimal("+b36.ZZZZZ") == 60466175.0 && NumberTheory.convOthBase2Decimal("+B1.") == 0.0 && NumberTheory.convOthBase2Decimal("+B1.111") == 3.0 && NumberTheory.convOthBase2Decimal("+B2.00101") == 5.0 && NumberTheory.convOthBase2Decimal("+B3.00121") == 16.0 && NumberTheory.convOthBase2Decimal("+B4.00123") == 27.0 && NumberTheory.convOthBase2Decimal("+B5.00341") == 96.0 && NumberTheory.convOthBase2Decimal("+B6.00352") == 140.0 && NumberTheory.convOthBase2Decimal("+B7.00256") == 139.0 && NumberTheory.convOthBase2Decimal("+B8.00376") == 254.0 && NumberTheory.convOthBase2Decimal("+O.00376") == 254.0 && NumberTheory.convOthBase2Decimal("+B.00101") == 5.0 && NumberTheory.convOthBase2Decimal("+B9.00821") == 667.0 && NumberTheory.convOthBase2Decimal("+B10.00394") == 394.0 && NumberTheory.convOthBase2Decimal("+B11.003a7") == 480.0 && NumberTheory.convOthBase2Decimal("+B12.00a5b") == 1511.0 && NumberTheory.convOthBase2Decimal("+B13.00acb") == 1857.0 && NumberTheory.convOthBase2Decimal("+B14.002ad") == 545.0 && NumberTheory.convOthBase2Decimal("+B15.00be4") == 2689.0 && NumberTheory.convOthBase2Decimal("+B16.00fa2") == 4002.0 && NumberTheory.convOthBase2Decimal("+H.00fa2") == 4002.0 && NumberTheory.convOthBase2Decimal("+B17.00ag6") == 3168.0 && NumberTheory.convOthBase2Decimal("+B18.00fgh") == 5165.0 && NumberTheory.convOthBase2Decimal("+B19.002i3") == 1067.0 && NumberTheory.convOthBase2Decimal("+B20.009cj") == 3859.0 && NumberTheory.convOthBase2Decimal("+B21.00k5f") == 8940.0 && NumberTheory.convOthBase2Decimal("+B22.00fl5") == 7727.0 && NumberTheory.convOthBase2Decimal("+B23.001am") == 781.0 && NumberTheory.convOthBase2Decimal("+B24.005nd") == 3445.0 && NumberTheory.convOthBase2Decimal("+B25.005nd5c") == 2320762.0 && NumberTheory.convOthBase2Decimal("+B26.003kpb5") == 1739639.0 && NumberTheory.convOthBase2Decimal("+B27.00iqh67") == 10090258.0 && NumberTheory.convOthBase2Decimal("+B28.00rkhb2") == 17048390.0 && NumberTheory.convOthBase2Decimal("+B29.008bifs") == 5942128.0 && NumberTheory.convOthBase2Decimal("+B30.002tgjb") == 2417981.0 && NumberTheory.convOthBase2Decimal("+B31.006puc0") == 6315103.0 && NumberTheory.convOthBase2Decimal("+B32.00c0pv0") == 12609504.0 && NumberTheory.convOthBase2Decimal("+B33.00v000w") == 36763583.0 && NumberTheory.convOthBase2Decimal("+B34.00np2xw") == 31721794.0 && NumberTheory.convOthBase2Decimal("+B35.00120y0") == 1587565.0 && NumberTheory.convOthBase2Decimal("+B36.00zzzzz") == 60466175.0 && NumberTheory.convOthBase2Decimal("-b1.") == 0.0 && NumberTheory.convOthBase2Decimal("-b1.111") == -3.0 && NumberTheory.convOthBase2Decimal("-b2.101") == -5.0 && NumberTheory.convOthBase2Decimal("-b3.121") == -16.0 && NumberTheory.convOthBase2Decimal("-b4.123") == -27.0 && NumberTheory.convOthBase2Decimal("-b5.341") == -96.0 && NumberTheory.convOthBase2Decimal("-b6.352") == -140.0 && NumberTheory.convOthBase2Decimal("-b7.256") == -139.0 && NumberTheory.convOthBase2Decimal("-b8.376") == -254.0 && NumberTheory.convOthBase2Decimal("-o.376") == -254.0 && NumberTheory.convOthBase2Decimal("-b.101") == -5.0 && NumberTheory.convOthBase2Decimal("-b9.821") == -667.0 && NumberTheory.convOthBase2Decimal("-b10.394") == -394.0 && NumberTheory.convOthBase2Decimal("-b11.3A7") == -480.0 && NumberTheory.convOthBase2Decimal("-b12.A5B") == -1511.0 && NumberTheory.convOthBase2Decimal("-b13.ACB") == -1857.0 && NumberTheory.convOthBase2Decimal("-b14.2AD") == -545.0 && NumberTheory.convOthBase2Decimal("-b15.BE4") == -2689.0 && NumberTheory.convOthBase2Decimal("-b16.FA2") == -4002.0 && NumberTheory.convOthBase2Decimal("-h.FA2") == -4002.0 && NumberTheory.convOthBase2Decimal("-b17.AG6") == -3168.0 && NumberTheory.convOthBase2Decimal("-b18.FGH") == -5165.0 && NumberTheory.convOthBase2Decimal("-b19.2I3") == -1067.0 && NumberTheory.convOthBase2Decimal("-b20.9CJ") == -3859.0 && NumberTheory.convOthBase2Decimal("-b21.K5F") == -8940.0 && NumberTheory.convOthBase2Decimal("-b22.FL5") == -7727.0 && NumberTheory.convOthBase2Decimal("-b23.1AM") == -781.0 && NumberTheory.convOthBase2Decimal("-b24.5ND") == -3445.0 && NumberTheory.convOthBase2Decimal("-b25.5ND5C") == -2320762.0 && NumberTheory.convOthBase2Decimal("-b26.3KPB5") == -1739639.0 && NumberTheory.convOthBase2Decimal("-b27.IQH67") == -10090258.0 && NumberTheory.convOthBase2Decimal("-b28.RKHB2") == -17048390.0 && NumberTheory.convOthBase2Decimal("-b29.8BIFS") == -5942128.0 && NumberTheory.convOthBase2Decimal("-b30.2TGJB") == -2417981.0 && NumberTheory.convOthBase2Decimal("-b31.6PUC0") == -6315103.0 && NumberTheory.convOthBase2Decimal("-b32.C0PV0") == -12609504.0 && NumberTheory.convOthBase2Decimal("-b33.V000W") == -36763583.0 && NumberTheory.convOthBase2Decimal("-b34.NP2XW") == -31721794.0 && NumberTheory.convOthBase2Decimal("-b35.120Y0") == -1587565.0 && NumberTheory.convOthBase2Decimal("-b36.ZZZZZ") == -60466175.0 && NumberTheory.convOthBase2Decimal("-B1.") == 0.0 && NumberTheory.convOthBase2Decimal("-B1.111") == -3.0 && NumberTheory.convOthBase2Decimal("-B2.00101") == -5.0 && NumberTheory.convOthBase2Decimal("-B3.00121") == -16.0 && NumberTheory.convOthBase2Decimal("-B4.00123") == -27.0 && NumberTheory.convOthBase2Decimal("-B5.00341") == -96.0 && NumberTheory.convOthBase2Decimal("-B6.00352") == -140.0 && NumberTheory.convOthBase2Decimal("-B7.00256") == -139.0 && NumberTheory.convOthBase2Decimal("-B8.00376") == -254.0 && NumberTheory.convOthBase2Decimal("-O.00376") == -254.0 && NumberTheory.convOthBase2Decimal("-B.00101") == -5.0 && NumberTheory.convOthBase2Decimal("-B9.00821") == -667.0 && NumberTheory.convOthBase2Decimal("-B10.00394") == -394.0 && NumberTheory.convOthBase2Decimal("-B11.003a7") == -480.0 && NumberTheory.convOthBase2Decimal("-B12.00a5b") == -1511.0 && NumberTheory.convOthBase2Decimal("-B13.00acb") == -1857.0 && NumberTheory.convOthBase2Decimal("-B14.002ad") == -545.0 && NumberTheory.convOthBase2Decimal("-B15.00be4") == -2689.0 && NumberTheory.convOthBase2Decimal("-B16.00fa2") == -4002.0 && NumberTheory.convOthBase2Decimal("-H.00fa2") == -4002.0 && NumberTheory.convOthBase2Decimal("-B17.00ag6") == -3168.0 && NumberTheory.convOthBase2Decimal("-B18.00fgh") == -5165.0 && NumberTheory.convOthBase2Decimal("-B19.002i3") == -1067.0 && NumberTheory.convOthBase2Decimal("-B20.009cj") == -3859.0 && NumberTheory.convOthBase2Decimal("-B21.00k5f") == -8940.0 && NumberTheory.convOthBase2Decimal("-B22.00fl5") == -7727.0 && NumberTheory.convOthBase2Decimal("-B23.001am") == -781.0 && NumberTheory.convOthBase2Decimal("-B24.005nd") == -3445.0 && NumberTheory.convOthBase2Decimal("-B25.005nd5c") == -2320762.0 && NumberTheory.convOthBase2Decimal("-B26.003kpb5") == -1739639.0 && NumberTheory.convOthBase2Decimal("-B27.00iqh67") == -10090258.0 && NumberTheory.convOthBase2Decimal("-B28.00rkhb2") == -17048390.0 && NumberTheory.convOthBase2Decimal("-B29.008bifs") == -5942128.0 && NumberTheory.convOthBase2Decimal("-B30.002tgjb") == -2417981.0 && NumberTheory.convOthBase2Decimal("-B31.006puc0") == -6315103.0 && NumberTheory.convOthBase2Decimal("-B32.00c0pv0") == -12609504.0 && NumberTheory.convOthBase2Decimal("-B33.00v000w") == -36763583.0 && NumberTheory.convOthBase2Decimal("-B34.00np2xw") == -31721794.0 && NumberTheory.convOthBase2Decimal("-B35.00120y0") == -1587565.0 && NumberTheory.convOthBase2Decimal("-B36.00zzzzz") == -60466175.0)
		{
			array[num3] = true;
		}
		num3++;
		if (NumberTheory.convDecimal2OthBase(0.0, 1).Equals("") && NumberTheory.convDecimal2OthBase(3.0, 1).Equals("111") && NumberTheory.convDecimal2OthBase(5.0, 2).Equals("101") && NumberTheory.convDecimal2OthBase(16.0, 3).Equals("121") && NumberTheory.convDecimal2OthBase(27.0, 4).Equals("123") && NumberTheory.convDecimal2OthBase(96.0, 5).Equals("341") && NumberTheory.convDecimal2OthBase(140.0, 6).Equals("352") && NumberTheory.convDecimal2OthBase(139.0, 7).Equals("256") && NumberTheory.convDecimal2OthBase(254.0, 8).Equals("376") && NumberTheory.convDecimal2OthBase(667.0, 9).Equals("821") && NumberTheory.convDecimal2OthBase(394.0, 10).Equals("394") && NumberTheory.convDecimal2OthBase(480.0, 11).Equals("3A7") && NumberTheory.convDecimal2OthBase(1511.0, 12).Equals("A5B") && NumberTheory.convDecimal2OthBase(1857.0, 13).Equals("ACB") && NumberTheory.convDecimal2OthBase(545.0, 14).Equals("2AD") && NumberTheory.convDecimal2OthBase(2689.0, 15).Equals("BE4") && NumberTheory.convDecimal2OthBase(4002.0, 16).Equals("FA2") && NumberTheory.convDecimal2OthBase(3168.0, 17).Equals("AG6") && NumberTheory.convDecimal2OthBase(5165.0, 18).Equals("FGH") && NumberTheory.convDecimal2OthBase(1067.0, 19).Equals("2I3") && NumberTheory.convDecimal2OthBase(3859.0, 20).Equals("9CJ") && NumberTheory.convDecimal2OthBase(8940.0, 21).Equals("K5F") && NumberTheory.convDecimal2OthBase(7727.0, 22).Equals("FL5") && NumberTheory.convDecimal2OthBase(781.0, 23).Equals("1AM") && NumberTheory.convDecimal2OthBase(3445.0, 24).Equals("5ND") && NumberTheory.convDecimal2OthBase(2320762.0, 25).Equals("5ND5C") && NumberTheory.convDecimal2OthBase(1739639.0, 26).Equals("3KPB5") && NumberTheory.convDecimal2OthBase(10090258.0, 27).Equals("IQH67") && NumberTheory.convDecimal2OthBase(17048390.0, 28).Equals("RKHB2") && NumberTheory.convDecimal2OthBase(5942128.0, 29).Equals("8BIFS") && NumberTheory.convDecimal2OthBase(2417981.0, 30).Equals("2TGJB") && NumberTheory.convDecimal2OthBase(6315103.0, 31).Equals("6PUC0") && NumberTheory.convDecimal2OthBase(12609504.0, 32).Equals("C0PV0") && NumberTheory.convDecimal2OthBase(36763583.0, 33).Equals("V000W") && NumberTheory.convDecimal2OthBase(31721794.0, 34).Equals("NP2XW") && NumberTheory.convDecimal2OthBase(1587565.0, 35).Equals("120Y0") && NumberTheory.convDecimal2OthBase(60466175.0, 36).Equals("ZZZZZ") && NumberTheory.convDecimal2OthBase(0.0, 1).Equals("") && NumberTheory.convDecimal2OthBase(-3.0, 1).Equals("-111") && NumberTheory.convDecimal2OthBase(-5.0, 2).Equals("-101") && NumberTheory.convDecimal2OthBase(-16.0, 3).Equals("-121") && NumberTheory.convDecimal2OthBase(-27.0, 4).Equals("-123") && NumberTheory.convDecimal2OthBase(-96.0, 5).Equals("-341") && NumberTheory.convDecimal2OthBase(-140.0, 6).Equals("-352") && NumberTheory.convDecimal2OthBase(-139.0, 7).Equals("-256") && NumberTheory.convDecimal2OthBase(-254.0, 8).Equals("-376") && NumberTheory.convDecimal2OthBase(-667.0, 9).Equals("-821") && NumberTheory.convDecimal2OthBase(-394.0, 10).Equals("-394") && NumberTheory.convDecimal2OthBase(-480.0, 11).Equals("-3A7") && NumberTheory.convDecimal2OthBase(-1511.0, 12).Equals("-A5B") && NumberTheory.convDecimal2OthBase(-1857.0, 13).Equals("-ACB") && NumberTheory.convDecimal2OthBase(-545.0, 14).Equals("-2AD") && NumberTheory.convDecimal2OthBase(-2689.0, 15).Equals("-BE4") && NumberTheory.convDecimal2OthBase(-4002.0, 16).Equals("-FA2") && NumberTheory.convDecimal2OthBase(-3168.0, 17).Equals("-AG6") && NumberTheory.convDecimal2OthBase(-5165.0, 18).Equals("-FGH") && NumberTheory.convDecimal2OthBase(-1067.0, 19).Equals("-2I3") && NumberTheory.convDecimal2OthBase(-3859.0, 20).Equals("-9CJ") && NumberTheory.convDecimal2OthBase(-8940.0, 21).Equals("-K5F") && NumberTheory.convDecimal2OthBase(-7727.0, 22).Equals("-FL5") && NumberTheory.convDecimal2OthBase(-781.0, 23).Equals("-1AM") && NumberTheory.convDecimal2OthBase(-3445.0, 24).Equals("-5ND") && NumberTheory.convDecimal2OthBase(-2320762.0, 25).Equals("-5ND5C") && NumberTheory.convDecimal2OthBase(-1739639.0, 26).Equals("-3KPB5") && NumberTheory.convDecimal2OthBase(-10090258.0, 27).Equals("-IQH67") && NumberTheory.convDecimal2OthBase(-17048390.0, 28).Equals("-RKHB2") && NumberTheory.convDecimal2OthBase(-5942128.0, 29).Equals("-8BIFS") && NumberTheory.convDecimal2OthBase(-2417981.0, 30).Equals("-2TGJB") && NumberTheory.convDecimal2OthBase(-6315103.0, 31).Equals("-6PUC0") && NumberTheory.convDecimal2OthBase(-12609504.0, 32).Equals("-C0PV0") && NumberTheory.convDecimal2OthBase(-36763583.0, 33).Equals("-V000W") && NumberTheory.convDecimal2OthBase(-31721794.0, 34).Equals("-NP2XW") && NumberTheory.convDecimal2OthBase(-1587565.0, 35).Equals("-120Y0") && NumberTheory.convDecimal2OthBase(-60466175.0, 36).Equals("-ZZZZZ"))
		{
			array[num3] = true;
		}
		num3++;
		if (NumberTheory.convDecimal2OthBase(0.0, 1, 0).Equals("") && NumberTheory.convDecimal2OthBase(3.0, 1, 0).Equals("111") && NumberTheory.convDecimal2OthBase(5.0, 2, 0).Equals("101") && NumberTheory.convDecimal2OthBase(16.0, 3, 0).Equals("121") && NumberTheory.convDecimal2OthBase(27.0, 4, 0).Equals("123") && NumberTheory.convDecimal2OthBase(96.0, 5, 0).Equals("341") && NumberTheory.convDecimal2OthBase(140.0, 6, 0).Equals("352") && NumberTheory.convDecimal2OthBase(139.0, 7, 0).Equals("256") && NumberTheory.convDecimal2OthBase(254.0, 8, 0).Equals("376") && NumberTheory.convDecimal2OthBase(667.0, 9, 0).Equals("821") && NumberTheory.convDecimal2OthBase(394.0, 10, 0).Equals("394") && NumberTheory.convDecimal2OthBase(480.0, 11, 0).Equals("3A7") && NumberTheory.convDecimal2OthBase(1511.0, 12, 0).Equals("A5B") && NumberTheory.convDecimal2OthBase(1857.0, 13, 0).Equals("ACB") && NumberTheory.convDecimal2OthBase(545.0, 14, 0).Equals("2AD") && NumberTheory.convDecimal2OthBase(2689.0, 15, 0).Equals("BE4") && NumberTheory.convDecimal2OthBase(4002.0, 16, 0).Equals("FA2") && NumberTheory.convDecimal2OthBase(3168.0, 17, 0).Equals("AG6") && NumberTheory.convDecimal2OthBase(5165.0, 18, 0).Equals("FGH") && NumberTheory.convDecimal2OthBase(1067.0, 19, 0).Equals("2I3") && NumberTheory.convDecimal2OthBase(3859.0, 20, 0).Equals("9CJ") && NumberTheory.convDecimal2OthBase(8940.0, 21, 0).Equals("K5F") && NumberTheory.convDecimal2OthBase(7727.0, 22, 0).Equals("FL5") && NumberTheory.convDecimal2OthBase(781.0, 23, 0).Equals("1AM") && NumberTheory.convDecimal2OthBase(3445.0, 24, 0).Equals("5ND") && NumberTheory.convDecimal2OthBase(2320762.0, 25, 0).Equals("5ND5C") && NumberTheory.convDecimal2OthBase(1739639.0, 26, 0).Equals("3KPB5") && NumberTheory.convDecimal2OthBase(10090258.0, 27, 0).Equals("IQH67") && NumberTheory.convDecimal2OthBase(17048390.0, 28, 0).Equals("RKHB2") && NumberTheory.convDecimal2OthBase(5942128.0, 29, 0).Equals("8BIFS") && NumberTheory.convDecimal2OthBase(2417981.0, 30, 0).Equals("2TGJB") && NumberTheory.convDecimal2OthBase(6315103.0, 31, 0).Equals("6PUC0") && NumberTheory.convDecimal2OthBase(12609504.0, 32, 0).Equals("C0PV0") && NumberTheory.convDecimal2OthBase(36763583.0, 33, 0).Equals("V000W") && NumberTheory.convDecimal2OthBase(31721794.0, 34, 0).Equals("NP2XW") && NumberTheory.convDecimal2OthBase(1587565.0, 35, 0).Equals("120Y0") && NumberTheory.convDecimal2OthBase(60466175.0, 36, 0).Equals("ZZZZZ") && NumberTheory.convDecimal2OthBase(0.0, 1, 0).Equals("") && NumberTheory.convDecimal2OthBase(-3.0, 1, 0).Equals("-111") && NumberTheory.convDecimal2OthBase(-5.0, 2, 0).Equals("-101") && NumberTheory.convDecimal2OthBase(-16.0, 3, 0).Equals("-121") && NumberTheory.convDecimal2OthBase(-27.0, 4, 0).Equals("-123") && NumberTheory.convDecimal2OthBase(-96.0, 5, 0).Equals("-341") && NumberTheory.convDecimal2OthBase(-140.0, 6, 0).Equals("-352") && NumberTheory.convDecimal2OthBase(-139.0, 7, 0).Equals("-256") && NumberTheory.convDecimal2OthBase(-254.0, 8, 0).Equals("-376") && NumberTheory.convDecimal2OthBase(-667.0, 9, 0).Equals("-821") && NumberTheory.convDecimal2OthBase(-394.0, 10, 0).Equals("-394") && NumberTheory.convDecimal2OthBase(-480.0, 11, 0).Equals("-3A7") && NumberTheory.convDecimal2OthBase(-1511.0, 12, 0).Equals("-A5B") && NumberTheory.convDecimal2OthBase(-1857.0, 13, 0).Equals("-ACB") && NumberTheory.convDecimal2OthBase(-545.0, 14, 0).Equals("-2AD") && NumberTheory.convDecimal2OthBase(-2689.0, 15, 0).Equals("-BE4") && NumberTheory.convDecimal2OthBase(-4002.0, 16, 0).Equals("-FA2") && NumberTheory.convDecimal2OthBase(-3168.0, 17, 0).Equals("-AG6") && NumberTheory.convDecimal2OthBase(-5165.0, 18, 0).Equals("-FGH") && NumberTheory.convDecimal2OthBase(-1067.0, 19, 0).Equals("-2I3") && NumberTheory.convDecimal2OthBase(-3859.0, 20, 0).Equals("-9CJ") && NumberTheory.convDecimal2OthBase(-8940.0, 21, 0).Equals("-K5F") && NumberTheory.convDecimal2OthBase(-7727.0, 22, 0).Equals("-FL5") && NumberTheory.convDecimal2OthBase(-781.0, 23, 0).Equals("-1AM") && NumberTheory.convDecimal2OthBase(-3445.0, 24, 0).Equals("-5ND") && NumberTheory.convDecimal2OthBase(-2320762.0, 25, 0).Equals("-5ND5C") && NumberTheory.convDecimal2OthBase(-1739639.0, 26, 0).Equals("-3KPB5") && NumberTheory.convDecimal2OthBase(-10090258.0, 27, 0).Equals("-IQH67") && NumberTheory.convDecimal2OthBase(-17048390.0, 28, 0).Equals("-RKHB2") && NumberTheory.convDecimal2OthBase(-5942128.0, 29, 0).Equals("-8BIFS") && NumberTheory.convDecimal2OthBase(-2417981.0, 30, 0).Equals("-2TGJB") && NumberTheory.convDecimal2OthBase(-6315103.0, 31, 0).Equals("-6PUC0") && NumberTheory.convDecimal2OthBase(-12609504.0, 32, 0).Equals("-C0PV0") && NumberTheory.convDecimal2OthBase(-36763583.0, 33, 0).Equals("-V000W") && NumberTheory.convDecimal2OthBase(-31721794.0, 34, 0).Equals("-NP2XW") && NumberTheory.convDecimal2OthBase(-1587565.0, 35, 0).Equals("-120Y0") && NumberTheory.convDecimal2OthBase(-60466175.0, 36, 0).Equals("-ZZZZZ"))
		{
			array[num3] = true;
		}
		num3++;
		if (NumberTheory.convDecimal2OthBase(0.0, 1, 1).Equals("b1.") && NumberTheory.convDecimal2OthBase(3.0, 1, 1).Equals("b1.111") && NumberTheory.convDecimal2OthBase(5.0, 2, 1).Equals("b2.101") && NumberTheory.convDecimal2OthBase(16.0, 3, 1).Equals("b3.121") && NumberTheory.convDecimal2OthBase(27.0, 4, 1).Equals("b4.123") && NumberTheory.convDecimal2OthBase(96.0, 5, 1).Equals("b5.341") && NumberTheory.convDecimal2OthBase(140.0, 6, 1).Equals("b6.352") && NumberTheory.convDecimal2OthBase(139.0, 7, 1).Equals("b7.256") && NumberTheory.convDecimal2OthBase(254.0, 8, 1).Equals("b8.376") && NumberTheory.convDecimal2OthBase(667.0, 9, 1).Equals("b9.821") && NumberTheory.convDecimal2OthBase(394.0, 10, 1).Equals("b10.394") && NumberTheory.convDecimal2OthBase(480.0, 11, 1).Equals("b11.3A7") && NumberTheory.convDecimal2OthBase(1511.0, 12, 1).Equals("b12.A5B") && NumberTheory.convDecimal2OthBase(1857.0, 13, 1).Equals("b13.ACB") && NumberTheory.convDecimal2OthBase(545.0, 14, 1).Equals("b14.2AD") && NumberTheory.convDecimal2OthBase(2689.0, 15, 1).Equals("b15.BE4") && NumberTheory.convDecimal2OthBase(4002.0, 16, 1).Equals("b16.FA2") && NumberTheory.convDecimal2OthBase(3168.0, 17, 1).Equals("b17.AG6") && NumberTheory.convDecimal2OthBase(5165.0, 18, 1).Equals("b18.FGH") && NumberTheory.convDecimal2OthBase(1067.0, 19, 1).Equals("b19.2I3") && NumberTheory.convDecimal2OthBase(3859.0, 20, 1).Equals("b20.9CJ") && NumberTheory.convDecimal2OthBase(8940.0, 21, 1).Equals("b21.K5F") && NumberTheory.convDecimal2OthBase(7727.0, 22, 1).Equals("b22.FL5") && NumberTheory.convDecimal2OthBase(781.0, 23, 1).Equals("b23.1AM") && NumberTheory.convDecimal2OthBase(3445.0, 24, 1).Equals("b24.5ND") && NumberTheory.convDecimal2OthBase(2320762.0, 25, 1).Equals("b25.5ND5C") && NumberTheory.convDecimal2OthBase(1739639.0, 26, 1).Equals("b26.3KPB5") && NumberTheory.convDecimal2OthBase(10090258.0, 27, 1).Equals("b27.IQH67") && NumberTheory.convDecimal2OthBase(17048390.0, 28, 1).Equals("b28.RKHB2") && NumberTheory.convDecimal2OthBase(5942128.0, 29, 1).Equals("b29.8BIFS") && NumberTheory.convDecimal2OthBase(2417981.0, 30, 1).Equals("b30.2TGJB") && NumberTheory.convDecimal2OthBase(6315103.0, 31, 1).Equals("b31.6PUC0") && NumberTheory.convDecimal2OthBase(12609504.0, 32, 1).Equals("b32.C0PV0") && NumberTheory.convDecimal2OthBase(36763583.0, 33, 1).Equals("b33.V000W") && NumberTheory.convDecimal2OthBase(31721794.0, 34, 1).Equals("b34.NP2XW") && NumberTheory.convDecimal2OthBase(1587565.0, 35, 1).Equals("b35.120Y0") && NumberTheory.convDecimal2OthBase(60466175.0, 36, 1).Equals("b36.ZZZZZ") && NumberTheory.convDecimal2OthBase(0.0, 1, 1).Equals("b1.") && NumberTheory.convDecimal2OthBase(-3.0, 1, 1).Equals("-b1.111") && NumberTheory.convDecimal2OthBase(-5.0, 2, 1).Equals("-b2.101") && NumberTheory.convDecimal2OthBase(-16.0, 3, 1).Equals("-b3.121") && NumberTheory.convDecimal2OthBase(-27.0, 4, 1).Equals("-b4.123") && NumberTheory.convDecimal2OthBase(-96.0, 5, 1).Equals("-b5.341") && NumberTheory.convDecimal2OthBase(-140.0, 6, 1).Equals("-b6.352") && NumberTheory.convDecimal2OthBase(-139.0, 7, 1).Equals("-b7.256") && NumberTheory.convDecimal2OthBase(-254.0, 8, 1).Equals("-b8.376") && NumberTheory.convDecimal2OthBase(-667.0, 9, 1).Equals("-b9.821") && NumberTheory.convDecimal2OthBase(-394.0, 10, 1).Equals("-b10.394") && NumberTheory.convDecimal2OthBase(-480.0, 11, 1).Equals("-b11.3A7") && NumberTheory.convDecimal2OthBase(-1511.0, 12, 1).Equals("-b12.A5B") && NumberTheory.convDecimal2OthBase(-1857.0, 13, 1).Equals("-b13.ACB") && NumberTheory.convDecimal2OthBase(-545.0, 14, 1).Equals("-b14.2AD") && NumberTheory.convDecimal2OthBase(-2689.0, 15, 1).Equals("-b15.BE4") && NumberTheory.convDecimal2OthBase(-4002.0, 16, 1).Equals("-b16.FA2") && NumberTheory.convDecimal2OthBase(-3168.0, 17, 1).Equals("-b17.AG6") && NumberTheory.convDecimal2OthBase(-5165.0, 18, 1).Equals("-b18.FGH") && NumberTheory.convDecimal2OthBase(-1067.0, 19, 1).Equals("-b19.2I3") && NumberTheory.convDecimal2OthBase(-3859.0, 20, 1).Equals("-b20.9CJ") && NumberTheory.convDecimal2OthBase(-8940.0, 21, 1).Equals("-b21.K5F") && NumberTheory.convDecimal2OthBase(-7727.0, 22, 1).Equals("-b22.FL5") && NumberTheory.convDecimal2OthBase(-781.0, 23, 1).Equals("-b23.1AM") && NumberTheory.convDecimal2OthBase(-3445.0, 24, 1).Equals("-b24.5ND") && NumberTheory.convDecimal2OthBase(-2320762.0, 25, 1).Equals("-b25.5ND5C") && NumberTheory.convDecimal2OthBase(-1739639.0, 26, 1).Equals("-b26.3KPB5") && NumberTheory.convDecimal2OthBase(-10090258.0, 27, 1).Equals("-b27.IQH67") && NumberTheory.convDecimal2OthBase(-17048390.0, 28, 1).Equals("-b28.RKHB2") && NumberTheory.convDecimal2OthBase(-5942128.0, 29, 1).Equals("-b29.8BIFS") && NumberTheory.convDecimal2OthBase(-2417981.0, 30, 1).Equals("-b30.2TGJB") && NumberTheory.convDecimal2OthBase(-6315103.0, 31, 1).Equals("-b31.6PUC0") && NumberTheory.convDecimal2OthBase(-12609504.0, 32, 1).Equals("-b32.C0PV0") && NumberTheory.convDecimal2OthBase(-36763583.0, 33, 1).Equals("-b33.V000W") && NumberTheory.convDecimal2OthBase(-31721794.0, 34, 1).Equals("-b34.NP2XW") && NumberTheory.convDecimal2OthBase(-1587565.0, 35, 1).Equals("-b35.120Y0") && NumberTheory.convDecimal2OthBase(-60466175.0, 36, 1).Equals("-b36.ZZZZZ"))
		{
			array[num3] = true;
		}
		num3++;
		if (NumberTheory.convDecimal2OthBase(0.0, 1, 2).Equals("b1.") && NumberTheory.convDecimal2OthBase(3.0, 1, 2).Equals("b1.111") && NumberTheory.convDecimal2OthBase(5.0, 2, 2).Equals("b.101") && NumberTheory.convDecimal2OthBase(16.0, 3, 2).Equals("b3.121") && NumberTheory.convDecimal2OthBase(27.0, 4, 2).Equals("b4.123") && NumberTheory.convDecimal2OthBase(96.0, 5, 2).Equals("b5.341") && NumberTheory.convDecimal2OthBase(140.0, 6, 2).Equals("b6.352") && NumberTheory.convDecimal2OthBase(139.0, 7, 2).Equals("b7.256") && NumberTheory.convDecimal2OthBase(254.0, 8, 2).Equals("o.376") && NumberTheory.convDecimal2OthBase(667.0, 9, 2).Equals("b9.821") && NumberTheory.convDecimal2OthBase(394.0, 10, 2).Equals("b10.394") && NumberTheory.convDecimal2OthBase(480.0, 11, 2).Equals("b11.3A7") && NumberTheory.convDecimal2OthBase(1511.0, 12, 2).Equals("b12.A5B") && NumberTheory.convDecimal2OthBase(1857.0, 13, 2).Equals("b13.ACB") && NumberTheory.convDecimal2OthBase(545.0, 14, 2).Equals("b14.2AD") && NumberTheory.convDecimal2OthBase(2689.0, 15, 2).Equals("b15.BE4") && NumberTheory.convDecimal2OthBase(4002.0, 16, 2).Equals("h.FA2") && NumberTheory.convDecimal2OthBase(3168.0, 17, 2).Equals("b17.AG6") && NumberTheory.convDecimal2OthBase(5165.0, 18, 2).Equals("b18.FGH") && NumberTheory.convDecimal2OthBase(1067.0, 19, 2).Equals("b19.2I3") && NumberTheory.convDecimal2OthBase(3859.0, 20, 2).Equals("b20.9CJ") && NumberTheory.convDecimal2OthBase(8940.0, 21, 2).Equals("b21.K5F") && NumberTheory.convDecimal2OthBase(7727.0, 22, 2).Equals("b22.FL5") && NumberTheory.convDecimal2OthBase(781.0, 23, 2).Equals("b23.1AM") && NumberTheory.convDecimal2OthBase(3445.0, 24, 2).Equals("b24.5ND") && NumberTheory.convDecimal2OthBase(2320762.0, 25, 2).Equals("b25.5ND5C") && NumberTheory.convDecimal2OthBase(1739639.0, 26, 2).Equals("b26.3KPB5") && NumberTheory.convDecimal2OthBase(10090258.0, 27, 2).Equals("b27.IQH67") && NumberTheory.convDecimal2OthBase(17048390.0, 28, 2).Equals("b28.RKHB2") && NumberTheory.convDecimal2OthBase(5942128.0, 29, 2).Equals("b29.8BIFS") && NumberTheory.convDecimal2OthBase(2417981.0, 30, 2).Equals("b30.2TGJB") && NumberTheory.convDecimal2OthBase(6315103.0, 31, 2).Equals("b31.6PUC0") && NumberTheory.convDecimal2OthBase(12609504.0, 32, 2).Equals("b32.C0PV0") && NumberTheory.convDecimal2OthBase(36763583.0, 33, 2).Equals("b33.V000W") && NumberTheory.convDecimal2OthBase(31721794.0, 34, 2).Equals("b34.NP2XW") && NumberTheory.convDecimal2OthBase(1587565.0, 35, 2).Equals("b35.120Y0") && NumberTheory.convDecimal2OthBase(60466175.0, 36, 2).Equals("b36.ZZZZZ") && NumberTheory.convDecimal2OthBase(0.0, 1, 2).Equals("b1.") && NumberTheory.convDecimal2OthBase(-3.0, 1, 2).Equals("-b1.111") && NumberTheory.convDecimal2OthBase(-5.0, 2, 2).Equals("-b.101") && NumberTheory.convDecimal2OthBase(-16.0, 3, 2).Equals("-b3.121") && NumberTheory.convDecimal2OthBase(-27.0, 4, 2).Equals("-b4.123") && NumberTheory.convDecimal2OthBase(-96.0, 5, 2).Equals("-b5.341") && NumberTheory.convDecimal2OthBase(-140.0, 6, 2).Equals("-b6.352") && NumberTheory.convDecimal2OthBase(-139.0, 7, 2).Equals("-b7.256") && NumberTheory.convDecimal2OthBase(-254.0, 8, 2).Equals("-o.376") && NumberTheory.convDecimal2OthBase(-667.0, 9, 2).Equals("-b9.821") && NumberTheory.convDecimal2OthBase(-394.0, 10, 2).Equals("-b10.394") && NumberTheory.convDecimal2OthBase(-480.0, 11, 2).Equals("-b11.3A7") && NumberTheory.convDecimal2OthBase(-1511.0, 12, 2).Equals("-b12.A5B") && NumberTheory.convDecimal2OthBase(-1857.0, 13, 2).Equals("-b13.ACB") && NumberTheory.convDecimal2OthBase(-545.0, 14, 2).Equals("-b14.2AD") && NumberTheory.convDecimal2OthBase(-2689.0, 15, 2).Equals("-b15.BE4") && NumberTheory.convDecimal2OthBase(-4002.0, 16, 2).Equals("-h.FA2") && NumberTheory.convDecimal2OthBase(-3168.0, 17, 2).Equals("-b17.AG6") && NumberTheory.convDecimal2OthBase(-5165.0, 18, 2).Equals("-b18.FGH") && NumberTheory.convDecimal2OthBase(-1067.0, 19, 2).Equals("-b19.2I3") && NumberTheory.convDecimal2OthBase(-3859.0, 20, 2).Equals("-b20.9CJ") && NumberTheory.convDecimal2OthBase(-8940.0, 21, 2).Equals("-b21.K5F") && NumberTheory.convDecimal2OthBase(-7727.0, 22, 2).Equals("-b22.FL5") && NumberTheory.convDecimal2OthBase(-781.0, 23, 2).Equals("-b23.1AM") && NumberTheory.convDecimal2OthBase(-3445.0, 24, 2).Equals("-b24.5ND") && NumberTheory.convDecimal2OthBase(-2320762.0, 25, 2).Equals("-b25.5ND5C") && NumberTheory.convDecimal2OthBase(-1739639.0, 26, 2).Equals("-b26.3KPB5") && NumberTheory.convDecimal2OthBase(-10090258.0, 27, 2).Equals("-b27.IQH67") && NumberTheory.convDecimal2OthBase(-17048390.0, 28, 2).Equals("-b28.RKHB2") && NumberTheory.convDecimal2OthBase(-5942128.0, 29, 2).Equals("-b29.8BIFS") && NumberTheory.convDecimal2OthBase(-2417981.0, 30, 2).Equals("-b30.2TGJB") && NumberTheory.convDecimal2OthBase(-6315103.0, 31, 2).Equals("-b31.6PUC0") && NumberTheory.convDecimal2OthBase(-12609504.0, 32, 2).Equals("-b32.C0PV0") && NumberTheory.convDecimal2OthBase(-36763583.0, 33, 2).Equals("-b33.V000W") && NumberTheory.convDecimal2OthBase(-31721794.0, 34, 2).Equals("-b34.NP2XW") && NumberTheory.convDecimal2OthBase(-1587565.0, 35, 2).Equals("-b35.120Y0") && NumberTheory.convDecimal2OthBase(-60466175.0, 36, 2).Equals("-b36.ZZZZZ"))
		{
			array[num3] = true;
		}
		num3++;
		double num19 = NumberTheory.convOthBase2Decimal((string)null);
		double num20 = NumberTheory.convOthBase2Decimal("1");
		double num21 = NumberTheory.convOthBase2Decimal("12");
		double num22 = NumberTheory.convOthBase2Decimal("b1.123");
		double num23 = NumberTheory.convOthBase2Decimal("b37.123");
		if (double.IsNaN(num19) && double.IsNaN(num20) && double.IsNaN(num21) && double.IsNaN(num22) && double.IsNaN(num23))
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("sin(x) + cos(x) + f(x,y) + x + y / z + 2*pi");
		string[] missingUserDefinedArguments = expression.getMissingUserDefinedArguments();
		if (missingUserDefinedArguments[0].Equals("x") && missingUserDefinedArguments[1].Equals("y") && missingUserDefinedArguments[2].Equals("z") && missingUserDefinedArguments.Length == 3)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("sin(x) + cos(x) + f(x,y) + x + y / z + 2*pi");
		string[] missingUserDefinedFunctions = expression.getMissingUserDefinedFunctions();
		if (missingUserDefinedFunctions[0].Equals("f") && missingUserDefinedFunctions.Length == 1)
		{
			array[num3] = true;
		}
		num3++;
		if (mXparser.checkIfRadiansMode() && !mXparser.checkIfDegreesMode())
		{
			array[num3] = true;
		}
		num3++;
		mXparser.setDegreesMode();
		if (!mXparser.checkIfRadiansMode() && mXparser.checkIfDegreesMode())
		{
			array[num3] = true;
		}
		num3++;
		mXparser.setRadiansMode();
		if (mXparser.checkIfRadiansMode() && !mXparser.checkIfDegreesMode())
		{
			array[num3] = true;
		}
		num3++;
		if (MathFunctions.roundHalfUp(0.0, 0) == 0.0 && MathFunctions.roundHalfUp(0.0, 1) == 0.0 && MathFunctions.roundHalfUp(0.0, 2) == 0.0 && MathFunctions.roundHalfUp(0.0, 100) == 0.0 && double.IsNaN(MathFunctions.roundHalfUp(0.0, -1)) && MathFunctions.roundHalfUp(1.0, 0) == 1.0 && MathFunctions.roundHalfUp(1.0, 1) == 1.0 && MathFunctions.roundHalfUp(1.0, 2) == 1.0 && MathFunctions.roundHalfUp(1.0, 100) == 1.0 && double.IsNaN(MathFunctions.roundHalfUp(1.0, -1)) && MathFunctions.roundHalfUp(9856.0, 0) == 9856.0 && MathFunctions.roundHalfUp(9856.0, 1) == 9856.0 && MathFunctions.roundHalfUp(9856.0, 2) == 9856.0 && MathFunctions.roundHalfUp(9856.0, 100) == 9856.0 && double.IsNaN(MathFunctions.roundHalfUp(9856.0, -1)) && MathFunctions.roundHalfUp(9.856E+303, 0) == 9.856E+303 && MathFunctions.roundHalfUp(9.856E+303, 1) == 9.856E+303 && MathFunctions.roundHalfUp(9.856E+303, 2) == 9.856E+303 && MathFunctions.roundHalfUp(9.856E+303, 100) == 9.856E+303 && double.IsNaN(MathFunctions.roundHalfUp(9.856E+303, -1)) && MathFunctions.roundHalfUp(-1.0, 0) == -1.0 && MathFunctions.roundHalfUp(-1.0, 1) == -1.0 && MathFunctions.roundHalfUp(-1.0, 2) == -1.0 && MathFunctions.roundHalfUp(-1.0, 100) == -1.0 && double.IsNaN(MathFunctions.roundHalfUp(-1.0, -1)) && MathFunctions.roundHalfUp(-9856.0, 0) == -9856.0 && MathFunctions.roundHalfUp(-9856.0, 1) == -9856.0 && MathFunctions.roundHalfUp(-9856.0, 2) == -9856.0 && MathFunctions.roundHalfUp(-9856.0, 100) == -9856.0 && double.IsNaN(MathFunctions.roundHalfUp(-9856.0, -1)) && MathFunctions.roundHalfUp(-9.856E+303, 0) == -9.856E+303 && MathFunctions.roundHalfUp(-9.856E+303, 1) == -9.856E+303 && MathFunctions.roundHalfUp(-9.856E+303, 2) == -9.856E+303 && MathFunctions.roundHalfUp(-9.856E+303, 100) == -9.856E+303 && double.IsNaN(MathFunctions.roundHalfUp(-9.856E+303, -1)) && MathFunctions.roundHalfUp(1E-05, 5) == 1E-05 && MathFunctions.roundHalfUp(1E-05, 6) == 1E-05 && MathFunctions.roundHalfUp(1E-05, 100) == 1E-05 && MathFunctions.roundHalfUp(1E-05, 500) == 1E-05 && MathFunctions.roundHalfUp(1E-05, 4) == 0.0 && MathFunctions.roundHalfUp(1E-05, 3) == 0.0 && MathFunctions.roundHalfUp(1E-05, 2) == 0.0 && MathFunctions.roundHalfUp(1E-05, 1) == 0.0 && MathFunctions.roundHalfUp(1E-05, 0) == 0.0 && MathFunctions.roundHalfUp(-1E-05, 5) == -1E-05 && MathFunctions.roundHalfUp(-1E-05, 6) == -1E-05 && MathFunctions.roundHalfUp(-1E-05, 100) == -1E-05 && MathFunctions.roundHalfUp(-1E-05, 500) == -1E-05 && MathFunctions.roundHalfUp(-1E-05, 4) == -0.0 && MathFunctions.roundHalfUp(-1E-05, 3) == -0.0 && MathFunctions.roundHalfUp(-1E-05, 2) == -0.0 && MathFunctions.roundHalfUp(-1E-05, 1) == -0.0 && MathFunctions.roundHalfUp(-1E-05, 0) == -0.0 && MathFunctions.roundHalfUp(10.000000000123, 14) == 10.000000000123 && MathFunctions.roundHalfUp(10.000000000123, 13) == 10.000000000123 && MathFunctions.roundHalfUp(10.000000000123, 12) == 10.000000000123 && MathFunctions.roundHalfUp(10.000000000123, 11) == 10.00000000012 && MathFunctions.roundHalfUp(10.000000000123, 10) == 10.0000000001 && MathFunctions.roundHalfUp(10.000000000123, 9) == 10.0 && MathFunctions.roundHalfUp(10.000000000123, 3) == 10.0 && MathFunctions.roundHalfUp(10.000000000123, 0) == 10.0 && MathFunctions.roundHalfUp(-10.000000000123, 14) == -10.000000000123 && MathFunctions.roundHalfUp(-10.000000000123, 13) == -10.000000000123 && MathFunctions.roundHalfUp(-10.000000000123, 12) == -10.000000000123 && MathFunctions.roundHalfUp(-10.000000000123, 11) == -10.00000000012 && MathFunctions.roundHalfUp(-10.000000000123, 10) == -10.0000000001 && MathFunctions.roundHalfUp(-10.000000000123, 9) == -10.0 && MathFunctions.roundHalfUp(-10.000000000123, 3) == -10.0 && MathFunctions.roundHalfUp(-10.000000000123, 0) == -10.0 && MathFunctions.roundHalfUp(100.444444444445, 200) == 100.444444444445 && MathFunctions.roundHalfUp(100.444444444445, 14) == 100.444444444445 && MathFunctions.roundHalfUp(100.444444444445, 13) == 100.444444444445 && MathFunctions.roundHalfUp(100.444444444445, 12) == 100.444444444445 && MathFunctions.roundHalfUp(100.444444444445, 11) == 100.44444444445 && MathFunctions.roundHalfUp(100.444444444445, 10) == 100.4444444444 && MathFunctions.roundHalfUp(100.444444444445, 9) == 100.444444444 && MathFunctions.roundHalfUp(100.444444444445, 8) == 100.44444444 && MathFunctions.roundHalfUp(100.444444444445, 7) == 100.4444444 && MathFunctions.roundHalfUp(100.444444444445, 6) == 100.444444 && MathFunctions.roundHalfUp(100.444444444445, 5) == 100.44444 && MathFunctions.roundHalfUp(100.444444444445, 4) == 100.4444 && MathFunctions.roundHalfUp(100.444444444445, 3) == 100.444 && MathFunctions.roundHalfUp(100.444444444445, 2) == 100.44 && MathFunctions.roundHalfUp(100.444444444445, 1) == 100.4 && MathFunctions.roundHalfUp(100.444444444445, 0) == 100.0 && MathFunctions.roundHalfUp(-100.444444444445, 200) == -100.444444444445 && MathFunctions.roundHalfUp(-100.444444444445, 14) == -100.444444444445 && MathFunctions.roundHalfUp(-100.444444444445, 13) == -100.444444444445 && MathFunctions.roundHalfUp(-100.444444444445, 12) == -100.444444444445 && MathFunctions.roundHalfUp(-100.444444444445, 11) == -100.44444444445 && MathFunctions.roundHalfUp(-100.444444444445, 10) == -100.4444444444 && MathFunctions.roundHalfUp(-100.444444444445, 9) == -100.444444444 && MathFunctions.roundHalfUp(-100.444444444445, 8) == -100.44444444 && MathFunctions.roundHalfUp(-100.444444444445, 7) == -100.4444444 && MathFunctions.roundHalfUp(-100.444444444445, 6) == -100.444444 && MathFunctions.roundHalfUp(-100.444444444445, 5) == -100.44444 && MathFunctions.roundHalfUp(-100.444444444445, 4) == -100.4444 && MathFunctions.roundHalfUp(-100.444444444445, 3) == -100.444 && MathFunctions.roundHalfUp(-100.444444444445, 2) == -100.44 && MathFunctions.roundHalfUp(-100.444444444445, 1) == -100.4 && MathFunctions.roundHalfUp(-100.444444444445, 0) == -100.0 && MathFunctions.roundHalfUp(1234567890.7654321, 100) == 1234567890.7654321 && MathFunctions.roundHalfUp(1234567890.7654321, 8) == 1234567890.7654321 && MathFunctions.roundHalfUp(1234567890.7654321, 7) == 1234567890.7654321 && MathFunctions.roundHalfUp(1234567890.7654321, 6) == 1234567890.765432 && MathFunctions.roundHalfUp(1234567890.7654321, 5) == 1234567890.76543 && MathFunctions.roundHalfUp(1234567890.7654321, 4) == 1234567890.7654 && MathFunctions.roundHalfUp(1234567890.7654321, 3) == 1234567890.765 && MathFunctions.roundHalfUp(1234567890.7654321, 2) == 1234567890.77 && MathFunctions.roundHalfUp(1234567890.7654321, 1) == 1234567890.8 && MathFunctions.roundHalfUp(1234567890.7654321, 0) == 1234567891.0 && MathFunctions.roundHalfUp(-1234567890.7654321, 100) == -1234567890.7654321 && MathFunctions.roundHalfUp(-1234567890.7654321, 8) == -1234567890.7654321 && MathFunctions.roundHalfUp(-1234567890.7654321, 7) == -1234567890.7654321 && MathFunctions.roundHalfUp(-1234567890.7654321, 6) == -1234567890.765432 && MathFunctions.roundHalfUp(-1234567890.7654321, 5) == -1234567890.76543 && MathFunctions.roundHalfUp(-1234567890.7654321, 4) == -1234567890.7654 && MathFunctions.roundHalfUp(-1234567890.7654321, 3) == -1234567890.765 && MathFunctions.roundHalfUp(-1234567890.7654321, 2) == -1234567890.77 && MathFunctions.roundHalfUp(-1234567890.7654321, 1) == -1234567890.8 && MathFunctions.roundHalfUp(-1234567890.7654321, 0) == -1234567891.0 && MathFunctions.roundHalfUp(5.9999999999, 11) == 5.9999999999 && MathFunctions.roundHalfUp(5.9999999999, 10) == 5.9999999999 && MathFunctions.roundHalfUp(5.9999999999, 9) == 6.0 && MathFunctions.roundHalfUp(5.9999999999, 3) == 6.0 && MathFunctions.roundHalfUp(5.9999999999, 0) == 6.0 && MathFunctions.roundHalfUp(-5.9999999999, 11) == -5.9999999999 && MathFunctions.roundHalfUp(-5.9999999999, 10) == -5.9999999999 && MathFunctions.roundHalfUp(-5.9999999999, 9) == -6.0 && MathFunctions.roundHalfUp(-5.9999999999, 3) == -6.0 && MathFunctions.roundHalfUp(-5.9999999999, 0) == -6.0 && MathFunctions.roundHalfUp(1.2300000000000001E+305, 307) == 1.2300000000000001E+305 && MathFunctions.roundHalfUp(1.2300000000000001E+305, 10) == 1.2300000000000001E+305 && MathFunctions.roundHalfUp(1.2300000000000001E+305, 1) == 1.2300000000000001E+305 && MathFunctions.roundHalfUp(1.2300000000000001E+305, 0) == 1.2300000000000001E+305 && MathFunctions.roundHalfUp(-1.2300000000000001E+305, 307) == -1.2300000000000001E+305 && MathFunctions.roundHalfUp(-1.2300000000000001E+305, 10) == -1.2300000000000001E+305 && MathFunctions.roundHalfUp(-1.2300000000000001E+305, 1) == -1.2300000000000001E+305 && MathFunctions.roundHalfUp(-1.2300000000000001E+305, 0) == -1.2300000000000001E+305 && double.IsNaN(MathFunctions.roundHalfUp(double.NaN, 0)) && double.IsPositiveInfinity(MathFunctions.roundHalfUp(double.PositiveInfinity, 100)) && double.IsNegativeInfinity(MathFunctions.roundHalfUp(double.NegativeInfinity, 100)))
		{
			array[num3] = true;
		}
		num3++;
		if (NumberTheory.toMixedFractionString(0.0).Equals("0") && NumberTheory.toMixedFractionString(1.0).Equals("1") && NumberTheory.toMixedFractionString(2.0).Equals("2") && NumberTheory.toMixedFractionString(1234567890.0).Equals("1234567890") && NumberTheory.toMixedFractionString(-1.0).Equals("-1") && NumberTheory.toMixedFractionString(-2.0).Equals("-2") && NumberTheory.toMixedFractionString(-1234567890.0).Equals("-1234567890") && NumberTheory.toMixedFractionString(0.5).Equals("1/2") && NumberTheory.toMixedFractionString(-0.5).Equals("-1/2") && NumberTheory.toMixedFractionString(2.0 / 3.0).Equals("2/3") && NumberTheory.toMixedFractionString(-2.0 / 3.0).Equals("-2/3") && NumberTheory.toMixedFractionString(263.0 / 326.0).Equals("263/326") && NumberTheory.toMixedFractionString(-263.0 / 326.0).Equals("-263/326") && NumberTheory.toMixedFractionString(2.8333333333333335).Equals("2+5/6") && NumberTheory.toMixedFractionString(-2.8333333333333335).Equals("-2-5/6") && NumberTheory.toMixedFractionString(2.8067484662576687).Equals("2+263/326") && NumberTheory.toMixedFractionString(-2.8067484662576687).Equals("-2-263/326") && NumberTheory.toMixedFractionString(20.80674846625767).Equals("20+263/326") && NumberTheory.toMixedFractionString(-20.80674846625767).Equals("-20-263/326") && NumberTheory.toMixedFractionString(200.80674846625766).Equals("200+263/326") && NumberTheory.toMixedFractionString(-200.80674846625766).Equals("-200-263/326") && NumberTheory.toMixedFractionString(2000.8067484662577).Equals("2000+263/326") && NumberTheory.toMixedFractionString(-2000.8067484662577).Equals("-2000-263/326") && NumberTheory.toMixedFractionString(20000.806748466257).Equals("20000+263/326") && NumberTheory.toMixedFractionString(-20000.806748466257).Equals("-20000-263/326") && NumberTheory.toMixedFractionString(200000.80674846625).Equals("200000+263/326") && NumberTheory.toMixedFractionString(-200000.80674846625).Equals("-200000-263/326") && NumberTheory.toMixedFractionString(2000000.8067484663).Equals("2000000+263/326") && NumberTheory.toMixedFractionString(-2000000.8067484663).Equals("-2000000-263/326") && NumberTheory.toMixedFractionString(20000000.806748465).Equals("20000000+263/326") && NumberTheory.toMixedFractionString(-20000000.806748465).Equals("-20000000-263/326") && NumberTheory.toMixedFractionString(200000000.80674848).Equals("200000000+263/326") && NumberTheory.toMixedFractionString(-200000000.80674848).Equals("-200000000-263/326") && NumberTheory.toMixedFractionString(2000000000.8067484).Equals("2000000000+263/326") && NumberTheory.toMixedFractionString(-2000000000.8067484).Equals("-2000000000-263/326") && NumberTheory.toMixedFractionString(20000000000.806747).Equals("20000000000+263/326") && NumberTheory.toMixedFractionString(-20000000000.806747).Equals("-20000000000-263/326"))
		{
			array[num3] = true;
		}
		num3++;
		if (NumberTheory.toFractionString(0.0).Equals("0") && NumberTheory.toFractionString(1.0).Equals("1") && NumberTheory.toFractionString(2.0).Equals("2") && NumberTheory.toFractionString(1234567890.0).Equals("1234567890") && NumberTheory.toFractionString(-1.0).Equals("-1") && NumberTheory.toFractionString(-2.0).Equals("-2") && NumberTheory.toFractionString(-1234567890.0).Equals("-1234567890") && NumberTheory.toFractionString(0.5).Equals("1/2") && NumberTheory.toFractionString(-0.5).Equals("-1/2") && NumberTheory.toFractionString(2.0 / 3.0).Equals("2/3") && NumberTheory.toFractionString(-2.0 / 3.0).Equals("-2/3") && NumberTheory.toFractionString(263.0 / 326.0).Equals("263/326") && NumberTheory.toFractionString(-263.0 / 326.0).Equals("-263/326") && NumberTheory.toFractionString(2.8333333333333335).Equals("17/6") && NumberTheory.toFractionString(-2.8333333333333335).Equals("-17/6") && NumberTheory.toFractionString(2.8067484662576687).Equals("915/326") && NumberTheory.toFractionString(-2.8067484662576687).Equals("-915/326") && NumberTheory.toFractionString(20.80674846625767).Equals("6783/326") && NumberTheory.toFractionString(-20.80674846625767).Equals("-6783/326") && NumberTheory.toFractionString(200.80674846625766).Equals("65463/326") && NumberTheory.toFractionString(-200.80674846625766).Equals("-65463/326") && NumberTheory.toFractionString(2000.8067484662577).Equals("652263/326") && NumberTheory.toFractionString(-2000.8067484662577).Equals("-652263/326") && NumberTheory.toFractionString(20000.806748466257).Equals("6520263/326") && NumberTheory.toFractionString(-20000.806748466257).Equals("-6520263/326") && NumberTheory.toFractionString(200000.80674846625).Equals("65200263/326") && NumberTheory.toFractionString(-200000.80674846625).Equals("-65200263/326") && NumberTheory.toFractionString(2000000.8067484663).Equals("652000263/326") && NumberTheory.toFractionString(-2000000.8067484663).Equals("-652000263/326") && NumberTheory.toFractionString(20000000.806748465).Equals("6520000263/326") && NumberTheory.toFractionString(-20000000.806748465).Equals("-6520000263/326") && NumberTheory.toFractionString(200000000.80674848).Equals("65200000263/326") && NumberTheory.toFractionString(-200000000.80674848).Equals("-65200000263/326") && NumberTheory.toFractionString(2000000000.8067484).Equals("652000000263/326") && NumberTheory.toFractionString(-2000000000.8067484).Equals("-652000000263/326") && NumberTheory.toFractionString(20000000000.806747).Equals("6520000000263/326") && NumberTheory.toFractionString(-20000000000.806747).Equals("-6520000000263/326"))
		{
			array[num3] = true;
		}
		num3++;
		Function function15 = new Function("f(...) = sum( i, 1, [npar], par(i) )");
		if (function15.calculate(1.0) == 1.0 && function15.calculate(1.0, 2.0) == 3.0 && function15.calculate(1.0, 2.0, 3.0) == 6.0 && function15.calculate(1.0, 2.0, 3.0, 4.0) == 10.0 && function15.calculate(1.0, 2.0, 3.0, 4.0, 5.0) == 15.0)
		{
			array[num3] = true;
		}
		num3++;
		FunExtVar functionExtensionVariadic = new FunExtVar();
		Function function16 = new Function("g", functionExtensionVariadic);
		if (function16.calculate(1.0) == 1.0 && function16.calculate(1.0, 2.0) == 3.0 && function16.calculate(1.0, 2.0, 3.0) == 6.0 && function16.calculate(1.0, 2.0, 3.0, 4.0) == 10.0 && function16.calculate(1.0, 2.0, 3.0, 4.0, 5.0) == 15.0)
		{
			array[num3] = true;
		}
		num3++;
		bool flag9 = mXparser.checkIfAlmostIntRounding();
		mXparser.disableAlmostIntRounding();
		bool flag10 = mXparser.checkIfAlmostIntRounding();
		mXparser.enableAlmostIntRounding();
		bool flag11 = mXparser.checkIfAlmostIntRounding();
		if (flag9 && !flag10 && flag11)
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("");
		copyOfInitialTokens = expression.getCopyOfInitialTokens();
		if (copyOfInitialTokens.Count == 0)
		{
			array[num3] = true;
		}
		num3++;
		argument13 = new Argument("AAAAA", 730000000.0);
		if (argument13.checkSyntax())
		{
			array[num3] = true;
		}
		num3++;
		argument13 = new Argument("AAAAA = 730000000");
		if (argument13.checkSyntax())
		{
			array[num3] = true;
		}
		num3++;
		argument13 = new Argument("AAAAA = y*730000000");
		if (!argument13.checkSyntax())
		{
			array[num3] = true;
		}
		num3++;
		argument14 = new Argument("y", 2.0);
		argument13 = new Argument("AAAAA = y*730000000", argument14);
		if (argument13.checkSyntax())
		{
			array[num3] = true;
		}
		num3++;
		expression = new Expression("f(2)-2 * [ww]+a+[qq1]");
		string[] missingUserDefinedUnits = expression.getMissingUserDefinedUnits();
		string[] missingUserDefinedArguments2 = expression.getMissingUserDefinedArguments();
		string[] missingUserDefinedFunctions2 = expression.getMissingUserDefinedFunctions();
		if (missingUserDefinedUnits.Length == 2 && missingUserDefinedArguments2.Length == 1 && missingUserDefinedFunctions2.Length == 1 && missingUserDefinedUnits[0].Equals("[ww]") && missingUserDefinedUnits[1].Equals("[qq1]") && missingUserDefinedArguments2[0].Equals("a") && missingUserDefinedFunctions2[0].Equals("f"))
		{
			array[num3] = true;
		}
		long num24 = mXparser.currentTimeMillis();
		int num25 = 0;
		int num26 = 0;
		for (int num27 = 0; num27 <= num3; num27++)
		{
			if (array[num27])
			{
				num25++;
				mXparser.consolePrintln("[" + num27 + "] OK");
			}
			else
			{
				num26++;
				mXparser.consolePrintln("[" + num27 + "] ERROR");
			}
		}
		mXparser.consolePrintln("OK : " + num25 + ", ERRORs: " + num26 + ", total time: " + (double)(num24 - num) / 1000.0 + " s.");
		for (int num28 = 0; num28 <= num3; num28++)
		{
			if (!array[num28])
			{
				mXparser.consolePrintln("ERROR: " + num3);
			}
		}
		mXparser.resetCancelCurrentCalculationFlag();
		return num26;
	}

	public static int Start()
	{
		return Start(10000);
	}

	public static void Main(string[] args)
	{
		Start();
		mXparser.resetCancelCurrentCalculationFlag();
	}
}
