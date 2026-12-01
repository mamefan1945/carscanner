using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.RegularExpressions;
using org.mariuszgromada.math.mxparser.mathcollection;
using org.mariuszgromada.math.mxparser.parsertokens;

namespace org.mariuszgromada.math.mxparser;

[CLSCompliant(true)]
public sealed class mXparser
{
	public const string VERSION = "4.3.0";

	public const string VERSION_CODE_NAME = "Caprica";

	public const string VERSION_NAME = "4.3.0 Caprica";

	internal const int NOT_FOUND = -1;

	internal const int FOUND = 0;

	private static volatile string CONSOLE_OUTPUT = "";

	private static volatile string CONSOLE_PREFIX = "[mXparser-v.4.3.0] ";

	private static volatile string CONSOLE_OUTPUT_PREFIX = CONSOLE_PREFIX;

	private static volatile int CONSOLE_ROW_NUMBER = 1;

	public static PrimesCache primesCache;

	public const int PRIMES_CACHE_NOT_INITIALIZED = -1;

	private static int THREADS_NUMBER = Environment.ProcessorCount;

	internal static volatile Expression mXparserExp = new Expression();

	internal static volatile bool ulpRounding = true;

	internal static volatile bool almostIntRounding = true;

	internal const int DEFAULT_MAX_RECURSION_CALLS = 200;

	internal static volatile int MAX_RECURSION_CALLS = 200;

	internal static volatile List<string> tokensToRemove = new List<string>();

	internal static volatile List<TokenModification> tokensToModify = new List<TokenModification>();

	internal static volatile bool degreesMode = false;

	internal static volatile bool overrideBuiltinTokens = false;

	internal static volatile int optionsChangesetNumber = 0;

	private static volatile bool cancelCurrentCalculationFlag = false;

	private static readonly DateTime Jan1st1970 = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc);

	public const string LICENSE = "                      mXparser - version 4.3.0\n         A flexible mathematical eXpressions parser for C#.\n                   (port from mXparser for JAVA)\n\nYou may use this software under the condition of Simplified BSD License:\n\nCopyright 2010-2018 MARIUSZ GROMADA. All rights reserved.\n\nRedistribution and use in source and binary forms, with or without modification, are\npermitted provided that the following conditions are met:\n\n   1. Redistributions of source code must retain the above copyright notice, this list of\n      conditions and the following disclaimer.\n\n   2. Redistributions in binary form must reproduce the above copyright notice, this list\n      of conditions and the following disclaimer in the documentation and/or other materials\n      provided with the distribution.\n\nTHIS SOFTWARE IS PROVIDED BY MARIUSZ GROMADA ``AS IS'' AND ANY EXPRESS OR IMPLIED\nWARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND\nFITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL MARIUSZ GROMADA OR\nCONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR\nCONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR\nSERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON\nANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING\nNEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF\nADVISED OF THE POSSIBILITY OF SUCH DAMAGE.\n\nThe views and conclusions contained in the software and documentation are those of the\nauthors and should not be interpreted as representing official policies, either expressed\nor implied, of MARIUSZ GROMADA.\n\nIf you have any questions/bugs feel free to contact:\n\n    Mariusz Gromada\n    mariuszgromada.org@gmail.com\n    http://mathspace.plt/\n    http://mathparser.org/\n    http://github.com/mariuszgromada/MathParser.org-mXparser\n    http://mariuszgromada.github.io/MathParser.org-mXparser/\n    http://mxparser.sourceforge.net/\n    http://bitbucket.org/mariuszgromada/mxparser/\n    http://mxparser.codeplex.com/\n    http://janetsudoku.mariuszgromada.org/\n";

	public const string NAMEv10 = "1.0";

	public const string NAMEv20 = "2.0";

	public const string NAMEv23 = "2.3";

	public const string NAMEv24 = "2.4";

	public const string NAMEv30 = "3.0";

	public const string NAMEv40 = "4.0";

	public const string NAMEv41 = "4.1";

	public const string NAMEv42 = "4.2";

	public const string NAMEv43 = "4.3";

	public static void initPrimesCache()
	{
		primesCache = new PrimesCache();
	}

	public static bool isInitPrimesCacheSuccessful()
	{
		if (primesCache == null)
		{
			return false;
		}
		lock (primesCache)
		{
			return primesCache.isInitSuccessful();
		}
	}

	public static void initPrimesCache(int mximumNumberInCache)
	{
		primesCache = new PrimesCache(mximumNumberInCache);
	}

	public static void initPrimesCache(PrimesCache primesCache)
	{
		mXparser.primesCache = primesCache;
	}

	public static void setNoPrimesCache()
	{
		primesCache = null;
	}

	public static int getMaxNumInPrimesCache()
	{
		if (primesCache != null)
		{
			lock (primesCache)
			{
				return primesCache.getMaxNumInCache();
			}
		}
		return -1;
	}

	public static int getThreadsNumber()
	{
		return THREADS_NUMBER;
	}

	public static void setDefaultThreadsNumber()
	{
		THREADS_NUMBER = Environment.ProcessorCount;
	}

	public static void setThreadsNumber(int threadsNumber)
	{
		if (threadsNumber > 0)
		{
			THREADS_NUMBER = threadsNumber;
		}
	}

	public static long currentTimeMillis()
	{
		return (long)(DateTime.UtcNow - Jan1st1970).TotalMilliseconds;
	}

	public static double getFunctionValue(Expression f, Argument x, double x0)
	{
		x.setArgumentValue(x0);
		return f.calculate();
	}

	public static double[] arrayList2double(List<double> numbers)
	{
		if (numbers == null)
		{
			return null;
		}
		int count = numbers.Count;
		double[] array = new double[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = numbers[i];
		}
		return array;
	}

	public static double[] getFunctionValues(Expression f, Argument index, double from, double to, double delta)
	{
		if (double.IsNaN(delta) || double.IsNaN(from) || double.IsNaN(to) || delta == 0.0)
		{
			return null;
		}
		int num = 0;
		double[] array;
		if (to >= from && delta > 0.0)
		{
			for (double num2 = from; num2 < to; num2 += delta)
			{
				num++;
			}
			num++;
			array = new double[num];
			int num3 = 0;
			for (double num4 = from; num4 < to; num4 += delta)
			{
				array[num3] = getFunctionValue(f, index, num4);
				num3++;
			}
			array[num3] = getFunctionValue(f, index, to);
		}
		else if (to <= from && delta < 0.0)
		{
			for (double num5 = from; num5 > to; num5 += delta)
			{
				num++;
			}
			num++;
			array = new double[num];
			int num6 = 0;
			for (double num7 = from; num7 > to; num7 += delta)
			{
				array[num6] = getFunctionValue(f, index, num7);
				num6++;
			}
			array[num6] = getFunctionValue(f, index, to);
		}
		else if (from == to)
		{
			num = 1;
			array = new double[num];
			array[0] = getFunctionValue(f, index, from);
		}
		else
		{
			array = null;
		}
		return array;
	}

	public static void setRandomGenerator(Random randomGenerator)
	{
		if (randomGenerator != null)
		{
			ProbabilityDistributions.randomGenerator = randomGenerator;
		}
	}

	public static void setExactComparison()
	{
		BinaryRelations.setExactComparison();
	}

	public static void setEpsilonComparison()
	{
		BinaryRelations.setEpsilonComparison();
	}

	public static void setEpsilon(double epsilon)
	{
		BinaryRelations.setEpsilon(epsilon);
	}

	public static void setDefaultEpsilon()
	{
		BinaryRelations.setDefaultEpsilon();
	}

	public static double getEpsilon()
	{
		return BinaryRelations.getEpsilon();
	}

	public static bool checkIfEpsilonMode()
	{
		return BinaryRelations.checkIfEpsilonMode();
	}

	public static bool checkIfExactMode()
	{
		return BinaryRelations.checkIfExactMode();
	}

	public static void enableUlpRounding()
	{
		ulpRounding = true;
	}

	public static void disableUlpRounding()
	{
		ulpRounding = false;
	}

	public static bool checkIfUlpRounding()
	{
		return ulpRounding;
	}

	public static void enableAlmostIntRounding()
	{
		almostIntRounding = true;
	}

	public static void disableAlmostIntRounding()
	{
		almostIntRounding = false;
	}

	public static bool checkIfAlmostIntRounding()
	{
		return almostIntRounding;
	}

	public static void setMaxAllowedRecursionDepth(int maxAllowedRecursionDepth)
	{
		MAX_RECURSION_CALLS = maxAllowedRecursionDepth;
	}

	public static int getMaxAllowedRecursionDepth()
	{
		return MAX_RECURSION_CALLS;
	}

	public static void setRadiansMode()
	{
		degreesMode = false;
	}

	public static void setDegreesMode()
	{
		degreesMode = true;
	}

	public static bool checkIfRadiansMode()
	{
		return !degreesMode;
	}

	public static bool checkIfDegreesMode()
	{
		return degreesMode;
	}

	public static void setToFractionInitSearchSize(long n)
	{
		NumberTheory.setToFractionInitSearchSize(n);
	}

	public static long getToFractionInitSearchSize()
	{
		return NumberTheory.getToFractionInitSearchSize();
	}

	public static void removeBuiltinTokens(params string[] tokens)
	{
		if (tokens == null)
		{
			return;
		}
		lock (tokensToRemove)
		{
			foreach (string text in tokens)
			{
				if (text != null && text.Length > 0 && !tokensToRemove.Contains(text))
				{
					tokensToRemove.Add(text);
				}
			}
			optionsChangesetNumber++;
		}
	}

	public static void unremoveBuiltinTokens(params string[] tokens)
	{
		if (tokens == null || tokens.Length == 0 || tokensToRemove.Count == 0)
		{
			return;
		}
		lock (tokensToRemove)
		{
			foreach (string text in tokens)
			{
				if (text != null)
				{
					tokensToRemove.Remove(text);
				}
			}
			optionsChangesetNumber++;
		}
	}

	public static void unremoveAllBuiltinTokens()
	{
		lock (tokensToRemove)
		{
			tokensToRemove.Clear();
			optionsChangesetNumber++;
		}
	}

	public static string[] getBuiltinTokensToRemove()
	{
		lock (tokensToRemove)
		{
			int count = tokensToRemove.Count;
			string[] array = new string[count];
			for (int i = 0; i < count; i++)
			{
				array[i] = tokensToRemove[i];
			}
			return array;
		}
	}

	public static void modifyBuiltinToken(string currentToken, string newToken)
	{
		if (currentToken == null || currentToken.Length == 0 || newToken == null || newToken.Length == 0)
		{
			return;
		}
		lock (tokensToModify)
		{
			foreach (TokenModification item in tokensToModify)
			{
				if (item.currentToken.Equals(currentToken))
				{
					return;
				}
			}
			TokenModification tokenModification = new TokenModification();
			tokenModification.currentToken = currentToken;
			tokenModification.newToken = newToken;
			tokenModification.newTokenDescription = null;
			tokensToModify.Add(tokenModification);
			optionsChangesetNumber++;
		}
	}

	public static void modifyBuiltinToken(string currentToken, string newToken, string newTokenDescription)
	{
		if (currentToken == null || currentToken.Length == 0 || newToken == null || newToken.Length == 0)
		{
			return;
		}
		lock (tokensToModify)
		{
			foreach (TokenModification item in tokensToModify)
			{
				if (item.currentToken.Equals(currentToken))
				{
					return;
				}
			}
			TokenModification tokenModification = new TokenModification();
			tokenModification.currentToken = currentToken;
			tokenModification.newToken = newToken;
			tokenModification.newTokenDescription = newTokenDescription;
			tokensToModify.Add(tokenModification);
			optionsChangesetNumber++;
		}
	}

	public static void unmodifyBuiltinTokens(params string[] currentOrNewTokens)
	{
		if (currentOrNewTokens == null || currentOrNewTokens.Length == 0 || tokensToModify.Count == 0)
		{
			return;
		}
		lock (tokensToModify)
		{
			List<TokenModification> list = new List<TokenModification>();
			foreach (string text in currentOrNewTokens)
			{
				if (text == null || text.Length <= 0)
				{
					continue;
				}
				foreach (TokenModification item in tokensToModify)
				{
					if (text.Equals(item.currentToken) || text.Equals(item.newToken))
					{
						list.Add(item);
					}
				}
			}
			foreach (TokenModification item2 in list)
			{
				tokensToModify.Remove(item2);
			}
			optionsChangesetNumber++;
		}
	}

	public static void unmodifyAllBuiltinTokens()
	{
		lock (tokensToModify)
		{
			tokensToModify.Clear();
			optionsChangesetNumber++;
		}
	}

	public static string[,] getBuiltinTokensToModify()
	{
		lock (tokensToModify)
		{
			int count = tokensToModify.Count;
			string[,] array = new string[count, 3];
			for (int i = 0; i < count; i++)
			{
				TokenModification tokenModification = tokensToModify[i];
				array[i, 0] = tokenModification.currentToken;
				array[i, 1] = tokenModification.newToken;
				array[i, 2] = tokenModification.newTokenDescription;
			}
			return array;
		}
	}

	public static void setToOverrideBuiltinTokens()
	{
		overrideBuiltinTokens = true;
		optionsChangesetNumber++;
	}

	public static void setNotToOverrideBuiltinTokens()
	{
		overrideBuiltinTokens = false;
		optionsChangesetNumber++;
	}

	public static bool checkIfsetToOverrideBuiltinTokens()
	{
		return overrideBuiltinTokens;
	}

	public static void setDefaultOptions()
	{
		enableUlpRounding();
		enableAlmostIntRounding();
		setMaxAllowedRecursionDepth(200);
		setNotToOverrideBuiltinTokens();
		unmodifyAllBuiltinTokens();
		setRadiansMode();
		resetCancelCurrentCalculationFlag();
		setDefaultEpsilon();
		setEpsilonComparison();
		setToFractionInitSearchSize(NumberTheory.DEFAULT_TO_FRACTION_INIT_SEARCH_SIZE);
		optionsChangesetNumber++;
	}

	public static string getTokenTypeDescription(int tokenTypeId)
	{
		string result = "";
		switch (tokenTypeId)
		{
		case 20:
			result = "Parser Symbol";
			break;
		case 0:
			result = "Number";
			break;
		case 1:
			result = "Operator";
			break;
		case 2:
			result = "Boolean Operator";
			break;
		case 3:
			result = "Binary Relation";
			break;
		case 4:
			result = "Unary Function";
			break;
		case 5:
			result = "Binary Function";
			break;
		case 6:
			result = "3-args Function";
			break;
		case 7:
			result = "Variadic Function";
			break;
		case 8:
			result = "Calculus Operator";
			break;
		case 10:
			result = "Random Variable";
			break;
		case 9:
			result = "Constant Value";
			break;
		case 101:
			result = "User defined argument";
			break;
		case 102:
			result = "User defined recursive argument";
			break;
		case 103:
			result = "User defined function";
			break;
		case 104:
			result = "User defined constant";
			break;
		case 12:
			result = "Unit";
			break;
		case 11:
			result = "Bitwise Operator";
			break;
		}
		return result;
	}

	public static string numberToHexString(int number)
	{
		return number.ToString("X");
	}

	public static string numberToHexString(long number)
	{
		return number.ToString("X");
	}

	public static string numberToHexString(double number)
	{
		return numberToHexString((long)number);
	}

	public static string hexString2AsciiString(string hexString)
	{
		string text = "";
		for (int i = 0; i < hexString.Length; i += 2)
		{
			int num = int.Parse(hexString.Substring(i, 2), NumberStyles.HexNumber);
			text += (char)num;
		}
		return text;
	}

	public static string numberToAsciiString(int number)
	{
		return hexString2AsciiString(numberToHexString(number));
	}

	public static string numberToAsciiString(long number)
	{
		return hexString2AsciiString(numberToHexString(number));
	}

	public static string numberToAsciiString(double number)
	{
		return hexString2AsciiString(numberToHexString(number));
	}

	public static double convOthBase2Decimal(string numberLiteral, int numeralSystemBase)
	{
		return NumberTheory.convOthBase2Decimal(numberLiteral, numeralSystemBase);
	}

	public static double convOthBase2Decimal(string numberLiteral)
	{
		return NumberTheory.convOthBase2Decimal(numberLiteral);
	}

	public static double convOthBase2Decimal(int numeralSystemBase, params int[] digits)
	{
		return NumberTheory.convOthBase2Decimal(numeralSystemBase, digits);
	}

	public static double convOthBase2Decimal(double numeralSystemBase, params double[] digits)
	{
		return NumberTheory.convOthBase2Decimal(numeralSystemBase, digits);
	}

	public static string convDecimal2OthBase(double decimalNumber, int numeralSystemBase)
	{
		return NumberTheory.convDecimal2OthBase(decimalNumber, numeralSystemBase);
	}

	public static string convDecimal2OthBase(double decimalNumber, int numeralSystemBase, int format)
	{
		return NumberTheory.convDecimal2OthBase(decimalNumber, numeralSystemBase, format);
	}

	public static double[] toFraction(double value)
	{
		return NumberTheory.toFraction(value);
	}

	public static double[] toMixedFraction(double value)
	{
		return NumberTheory.toMixedFraction(value);
	}

	public static string fractionToString(double[] fraction)
	{
		return NumberTheory.fractionToString(fraction);
	}

	public static string toFractionString(double value)
	{
		return NumberTheory.toFractionString(value);
	}

	public static string toMixedFractionString(double value)
	{
		return NumberTheory.toMixedFractionString(value);
	}

	public static void doNothing(object o)
	{
	}

	private static void consoleWriteLine(object o)
	{
	}

	private static void consoleWriteLine()
	{
	}

	private static void consoleWrite(object o)
	{
	}

	public static void consolePrintln(object o)
	{
		lock (CONSOLE_OUTPUT)
		{
			if (CONSOLE_ROW_NUMBER == 1 && CONSOLE_OUTPUT.Equals(""))
			{
				consoleWrite(CONSOLE_PREFIX);
				CONSOLE_OUTPUT = CONSOLE_PREFIX;
			}
			consoleWriteLine(o);
			CONSOLE_ROW_NUMBER++;
			consoleWrite(CONSOLE_PREFIX);
			CONSOLE_OUTPUT = CONSOLE_OUTPUT + o?.ToString() + "\n" + CONSOLE_OUTPUT_PREFIX;
		}
	}

	public static void consolePrintln(string[] stringArray)
	{
		if (stringArray == null)
		{
			consolePrintln("null");
			return;
		}
		for (int i = 0; i < stringArray.Length; i++)
		{
			consolePrintln(stringArray[i]);
		}
	}

	public static void consolePrintln()
	{
		lock (CONSOLE_OUTPUT)
		{
			if (CONSOLE_ROW_NUMBER == 1 && CONSOLE_OUTPUT.Equals(""))
			{
				consoleWrite(CONSOLE_PREFIX);
				CONSOLE_OUTPUT = CONSOLE_PREFIX;
			}
			consoleWriteLine();
			CONSOLE_ROW_NUMBER++;
			consoleWrite(CONSOLE_PREFIX);
			CONSOLE_OUTPUT = CONSOLE_OUTPUT + "\n" + CONSOLE_OUTPUT_PREFIX;
		}
	}

	public static void consolePrint(object o)
	{
		lock (CONSOLE_OUTPUT)
		{
			if (CONSOLE_ROW_NUMBER == 1 && CONSOLE_OUTPUT.Equals(""))
			{
				consoleWrite(CONSOLE_PREFIX);
				CONSOLE_OUTPUT = CONSOLE_PREFIX;
			}
			consoleWrite(o);
			CONSOLE_OUTPUT += o;
		}
	}

	public static void resetConsoleOutput()
	{
		lock (CONSOLE_OUTPUT)
		{
			CONSOLE_OUTPUT = "";
			CONSOLE_ROW_NUMBER = 1;
		}
	}

	public static void setDefaultConsolePrefix()
	{
		lock (CONSOLE_PREFIX)
		{
			CONSOLE_PREFIX = "[mXparser-v.4.3.0] ";
		}
	}

	public static void setDefaultConsoleOutputPrefix()
	{
		lock (CONSOLE_OUTPUT_PREFIX)
		{
			CONSOLE_OUTPUT_PREFIX = "[mXparser-v.4.3.0] ";
		}
	}

	public static void setConsolePrefix(string consolePrefix)
	{
		lock (CONSOLE_PREFIX)
		{
			CONSOLE_PREFIX = consolePrefix;
		}
	}

	public static void setConsoleOutputPrefix(string consoleOutputPrefix)
	{
		lock (CONSOLE_OUTPUT_PREFIX)
		{
			CONSOLE_OUTPUT_PREFIX = consoleOutputPrefix;
		}
	}

	public static string getConsoleOutput()
	{
		return CONSOLE_OUTPUT;
	}

	public static string getHelp()
	{
		lock (mXparserExp)
		{
			return mXparserExp.getHelp();
		}
	}

	public static string getHelp(string word)
	{
		lock (mXparserExp)
		{
			return mXparserExp.getHelp(word);
		}
	}

	public static void consolePrintHelp()
	{
		consoleWriteLine(getHelp());
	}

	public static void consolePrintHelp(string word)
	{
		consoleWriteLine(getHelp(word));
	}

	public static List<KeyWord> getKeyWords()
	{
		lock (mXparserExp)
		{
			return mXparserExp.getKeyWords();
		}
	}

	public static List<KeyWord> getKeyWords(string query)
	{
		lock (mXparserExp)
		{
			return mXparserExp.getKeyWords(query);
		}
	}

	public static bool regexMatch(string str, string pattern)
	{
		return Regex.IsMatch(str, "^(" + pattern + ")$");
	}

	public static void consolePrintTokens(List<Token> tokens)
	{
		Expression.showTokens(tokens);
	}

	public static string getLicense()
	{
		return "                      mXparser - version 4.3.0\n         A flexible mathematical eXpressions parser for C#.\n                   (port from mXparser for JAVA)\n\nYou may use this software under the condition of Simplified BSD License:\n\nCopyright 2010-2018 MARIUSZ GROMADA. All rights reserved.\n\nRedistribution and use in source and binary forms, with or without modification, are\npermitted provided that the following conditions are met:\n\n   1. Redistributions of source code must retain the above copyright notice, this list of\n      conditions and the following disclaimer.\n\n   2. Redistributions in binary form must reproduce the above copyright notice, this list\n      of conditions and the following disclaimer in the documentation and/or other materials\n      provided with the distribution.\n\nTHIS SOFTWARE IS PROVIDED BY MARIUSZ GROMADA ``AS IS'' AND ANY EXPRESS OR IMPLIED\nWARRANTIES, INCLUDING, BUT NOT LIMITED TO, THE IMPLIED WARRANTIES OF MERCHANTABILITY AND\nFITNESS FOR A PARTICULAR PURPOSE ARE DISCLAIMED. IN NO EVENT SHALL MARIUSZ GROMADA OR\nCONTRIBUTORS BE LIABLE FOR ANY DIRECT, INDIRECT, INCIDENTAL, SPECIAL, EXEMPLARY, OR\nCONSEQUENTIAL DAMAGES (INCLUDING, BUT NOT LIMITED TO, PROCUREMENT OF SUBSTITUTE GOODS OR\nSERVICES; LOSS OF USE, DATA, OR PROFITS; OR BUSINESS INTERRUPTION) HOWEVER CAUSED AND ON\nANY THEORY OF LIABILITY, WHETHER IN CONTRACT, STRICT LIABILITY, OR TORT (INCLUDING\nNEGLIGENCE OR OTHERWISE) ARISING IN ANY WAY OUT OF THE USE OF THIS SOFTWARE, EVEN IF\nADVISED OF THE POSSIBILITY OF SUCH DAMAGE.\n\nThe views and conclusions contained in the software and documentation are those of the\nauthors and should not be interpreted as representing official policies, either expressed\nor implied, of MARIUSZ GROMADA.\n\nIf you have any questions/bugs feel free to contact:\n\n    Mariusz Gromada\n    mariuszgromada.org@gmail.com\n    http://mathspace.plt/\n    http://mathparser.org/\n    http://github.com/mariuszgromada/MathParser.org-mXparser\n    http://mariuszgromada.github.io/MathParser.org-mXparser/\n    http://mxparser.sourceforge.net/\n    http://bitbucket.org/mariuszgromada/mxparser/\n    http://mxparser.codeplex.com/\n    http://janetsudoku.mariuszgromada.org/\n";
	}

	public static void wait(int n)
	{
		long num = DateTime.Now.Millisecond;
		long num2;
		do
		{
			num2 = DateTime.Now.Millisecond;
		}
		while (num2 - num < n);
	}

	public static void cancelCurrentCalculation()
	{
		cancelCurrentCalculationFlag = true;
	}

	public static void resetCancelCurrentCalculationFlag()
	{
		cancelCurrentCalculationFlag = false;
	}

	public static bool isCurrentCalculationCancelled()
	{
		return cancelCurrentCalculationFlag;
	}
}
