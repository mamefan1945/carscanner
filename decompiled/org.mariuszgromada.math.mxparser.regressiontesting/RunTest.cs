namespace org.mariuszgromada.math.mxparser.regressiontesting;

public class RunTest
{
	public static int Start(params string[] args)
	{
		int num = 0;
		if (args != null)
		{
			foreach (string obj in args)
			{
				if (obj.Equals("reg"))
				{
					mXparser.consolePrintln();
					mXparser.consolePrintln();
					mXparser.consolePrintln("====================================================================");
					mXparser.consolePrintln("=== Expression regression tests - Starting");
					num += RegTestExpression.Start();
					mXparser.consolePrintln("=== Expression regression tests - Finished");
					mXparser.consolePrintln("====================================================================");
					mXparser.consolePrintln();
					mXparser.consolePrintln();
				}
				if (obj.Equals("api"))
				{
					mXparser.consolePrintln();
					mXparser.consolePrintln();
					mXparser.consolePrintln("====================================================================");
					mXparser.consolePrintln("=== mXparser API regression test - Starting");
					num += RegTestExpressionAPI.Start();
					mXparser.consolePrintln("=== mXparser API regression test - Finished");
					mXparser.consolePrintln("====================================================================");
					mXparser.consolePrintln();
					mXparser.consolePrintln();
				}
				if (obj.Equals("syn"))
				{
					mXparser.consolePrintln();
					mXparser.consolePrintln();
					mXparser.consolePrintln("====================================================================");
					mXparser.consolePrintln("=== Syntax checking regression tests - Starting");
					num += RegTestSyntax.Start();
					mXparser.consolePrintln("=== Syntax checking regression tests - Finished");
					mXparser.consolePrintln("====================================================================");
					mXparser.consolePrintln();
					mXparser.consolePrintln();
				}
				if (obj.Equals("perf"))
				{
					mXparser.consolePrintln();
					mXparser.consolePrintln();
					mXparser.consolePrintln("====================================================================");
					mXparser.consolePrintln("=== Performance tests - Starting");
					num += PerformanceTests.Start();
					mXparser.consolePrintln("=== Performance tests - Finished");
					mXparser.consolePrintln("====================================================================");
					mXparser.consolePrintln();
					mXparser.consolePrintln();
				}
			}
		}
		mXparser.resetCancelCurrentCalculationFlag();
		return num;
	}

	public static void Main(string[] args)
	{
		Start(args);
		mXparser.resetCancelCurrentCalculationFlag();
	}
}
