namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class Test019Thread : TestThread
{
	internal Test019Thread(PerformanceTestResult test)
		: base(test)
	{
	}

	protected override void testScenario()
	{
		Expression expression = new Expression("");
		for (int i = 0; i <= iterNum; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				break;
			}
			expression = new Expression("sin(2+(3*4)^2)/10");
		}
		expression.calculate();
	}
}
