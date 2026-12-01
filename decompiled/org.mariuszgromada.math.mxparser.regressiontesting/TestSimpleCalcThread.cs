namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class TestSimpleCalcThread : TestThread
{
	internal TestSimpleCalcThread(PerformanceTestResult test)
		: base(test)
	{
	}

	protected override void testScenario()
	{
		Expression expression = new Expression(test.exprStr);
		for (int i = 0; i <= iterNum; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				break;
			}
			expression.calculate();
		}
	}
}
