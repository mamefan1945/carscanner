namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class Test020Thread : TestThread
{
	internal Test020Thread(PerformanceTestResult test)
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
			expression.setExpressionString("sin(2+(3*4)^2)/10");
			expression.checkSyntax();
		}
	}
}
