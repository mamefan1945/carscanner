namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class Test018Thread : TestThread
{
	internal Test018Thread(PerformanceTestResult test)
		: base(test)
	{
	}

	protected override void testScenario()
	{
		Function function = new Function("f", "x", "x");
		for (int i = 0; i <= iterNum; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				break;
			}
			function = new Function("f(x,y)=x+y");
		}
		function.calculate(1.0, 2.0);
	}
}
