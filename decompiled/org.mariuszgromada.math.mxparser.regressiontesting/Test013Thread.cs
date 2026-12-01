namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class Test013Thread : TestThread
{
	internal Test013Thread(PerformanceTestResult test)
		: base(test)
	{
	}

	protected override void testScenario()
	{
		Constant constant = new Constant("c", 5.0);
		for (int i = 0; i <= iterNum; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				break;
			}
			constant = new Constant("c", 5.0);
		}
		constant.getConstantValue();
	}
}
