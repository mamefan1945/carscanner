namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class Test016Thread : TestThread
{
	internal Test016Thread(PerformanceTestResult test)
		: base(test)
	{
	}

	protected override void testScenario()
	{
		Argument argument = new Argument("x", 2.0);
		for (int i = 0; i <= iterNum; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				break;
			}
			argument = new Argument("x=5");
		}
		argument.getArgumentValue();
	}
}
