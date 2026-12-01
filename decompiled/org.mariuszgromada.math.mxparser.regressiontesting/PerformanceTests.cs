using System;

namespace org.mariuszgromada.math.mxparser.regressiontesting;

[CLSCompliant(true)]
public class PerformanceTests
{
	private static PerformanceTestResult[] tests;

	private static void createRunJoinThreads(PerformanceTestResult test, int classId)
	{
		test.testInit();
		TestThread[] array = new TestThread[test.threadsNum];
		for (int i = 0; i < test.threadsNum; i++)
		{
			switch (classId)
			{
			case 0:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 1:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 2:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 3:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 4:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 5:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 6:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 7:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 8:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 9:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 10:
				array[i] = new TestSimpleCalcThread(test);
				break;
			case 11:
				array[i] = new Test011Thread(test);
				break;
			case 12:
				array[i] = new Test012Thread(test);
				break;
			case 13:
				array[i] = new Test013Thread(test);
				break;
			case 14:
				array[i] = new Test014Thread(test);
				break;
			case 15:
				array[i] = new Test015Thread(test);
				break;
			case 16:
				array[i] = new Test016Thread(test);
				break;
			case 17:
				array[i] = new Test017Thread(test);
				break;
			case 18:
				array[i] = new Test018Thread(test);
				break;
			case 19:
				array[i] = new Test019Thread(test);
				break;
			case 20:
				array[i] = new Test020Thread(test);
				break;
			}
			array[i].run();
		}
		test.testClose();
	}

	private static void test000(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - addition. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "2+3";
		createRunJoinThreads(test, 0);
	}

	private static void test001(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - multiplication. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "2*3";
		createRunJoinThreads(test, 1);
	}

	private static void test002(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - division. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "2/3";
		createRunJoinThreads(test, 2);
	}

	private static void test003(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - power. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "2^3";
		createRunJoinThreads(test, 3);
	}

	private static void test004(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - sinus. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "sin(3)";
		createRunJoinThreads(test, 4);
	}

	private static void test005(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - 2 additions. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "2+3+4";
		createRunJoinThreads(test, 5);
	}

	private static void test006(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - 3 additions. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "2+3+4+5";
		createRunJoinThreads(test, 6);
	}

	private static void test007(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - 3 additions + 1 parenthesis. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "2+(3+4)+5";
		createRunJoinThreads(test, 7);
	}

	private static void test008(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - 3 additions + 2 brackets. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "(2+3)+(4+5)";
		createRunJoinThreads(test, 8);
	}

	private static void test009(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - 3 additions + 2 brackets. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "2+(3+(4+5))";
		createRunJoinThreads(test, 9);
	}

	private static void test010(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Combination of different operations. Expression created once. Iteration: repeatedly recalculated same expression.";
		test.iterNum = 20000000;
		test.exprStr = "sin(2+(3*4)^2)/10";
		createRunJoinThreads(test, 10);
	}

	private static void test011(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Simple calculations - addition with argument. Expression created once, containing argument 'x'. Iteration: argument value is being modified (increased), then expression is recalculated";
		test.iterNum = 20000000;
		test.exprStr = "2+x";
		createRunJoinThreads(test, 11);
	}

	private static void test012(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "User defined function f(x,y)=3*x+4*y. Expression &Function created once, containing argument 'x'. Iteration: argument value is being modified (increased), then expression is recalculated";
		test.iterNum = 2000000;
		test.exprStr = "3*f(x,y)-(2*x+3*y)";
		createRunJoinThreads(test, 12);
	}

	private static void test013(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Creating constants: Iteration: Constant c = new Constant(\"c\", 5)";
		test.iterNum = 1000000;
		test.exprStr = "Constant c = new Constant(\"c\", 5)";
		createRunJoinThreads(test, 13);
	}

	private static void test014(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Creating constants: Iteration: Constant c = new Constant(\"c=5\")";
		test.iterNum = 100000;
		test.exprStr = "Constant c = new Constant(\"c=5\")";
		createRunJoinThreads(test, 14);
	}

	private static void test015(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Creating arguments: Iteration: Argument x = new Argument(\"x\", 5)";
		test.iterNum = 1000000;
		test.exprStr = "Argument x = new Argument(\"x\", 5)";
		createRunJoinThreads(test, 15);
	}

	private static void test016(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Creating arguments: Iteration: Argument x = new Argument(\"x=5\")";
		test.iterNum = 100000;
		test.exprStr = "Argument x = new Argument(\"x=5\")";
		createRunJoinThreads(test, 16);
	}

	private static void test017(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Creating functions: Iteration: Function f = new Function(\"f\", \"x+y\", \"x\", \"y\")";
		test.iterNum = 1000000;
		test.exprStr = "Function f = new Function(\"f\", \"x+y\", \"x\", \"y\")";
		createRunJoinThreads(test, 17);
	}

	private static void test018(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Creating functions: Iteration: Function f = new Function(\"f(x,y)=x+y\")";
		test.iterNum = 100000;
		test.exprStr = "Function f = new Function(\"f(x,y)=x+y\")";
		createRunJoinThreads(test, 18);
	}

	private static void test019(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Creating expressions: Iteration: Expression e = new Expression(\"sin(2+(3*4)^2)/10\")";
		test.iterNum = 1000000;
		test.exprStr = "Expression e = new Expression(\"sin(2+(3*4)^2)/10\")";
		createRunJoinThreads(test, 19);
	}

	private static void test020(PerformanceTestResult test, int testId)
	{
		test.Id = testId;
		test.description = "Creating expressions + checking syntax: Iteration: Expression e = new Expression(\"sin(2+(3*4)^2)/10\")";
		test.iterNum = 100000;
		test.exprStr = "Expression e = new Expression(\"sin(2+(3*4)^2)/10\")";
		createRunJoinThreads(test, 20);
	}

	public static int Start(int threadsNum)
	{
		mXparser.disableUlpRounding();
		if (threadsNum <= 0)
		{
			threadsNum = mXparser.getThreadsNumber();
		}
		tests = new PerformanceTestResult[100];
		int num = -1;
		tests[++num] = new PerformanceTestResult(threadsNum);
		test000(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test001(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test002(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test003(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test004(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test005(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test006(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test007(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test008(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test009(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test010(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test011(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test012(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test013(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test014(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test015(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test016(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test017(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test018(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test019(tests[num], num);
		tests[++num] = new PerformanceTestResult(threadsNum);
		test020(tests[num], num);
		return 20 - num;
	}

	public static int Start()
	{
		return Start(mXparser.getThreadsNumber());
	}

	public static void Main(string[] args)
	{
		if (args.Length != 0)
		{
			int num = int.Parse(args[0]);
			if (num > 0)
			{
				Start(num);
			}
			else
			{
				Start();
			}
		}
		else
		{
			Start();
		}
	}
}
