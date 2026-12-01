namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class Test011Thread : TestThread
{
	internal Test011Thread(PerformanceTestResult test)
		: base(test)
	{
	}

	protected override void testScenario()
	{
		Argument argument = new Argument("x");
		Expression expression = new Expression(test.exprStr, argument);
		for (int i = 0; i <= iterNum; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				break;
			}
			argument.setArgumentValue(i);
			expression.calculate();
		}
	}
}
