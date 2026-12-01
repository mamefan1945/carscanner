namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal abstract class TestThread
{
	protected int iterNum;

	protected PerformanceTestResult test;

	internal TestThread(PerformanceTestResult test)
	{
		this.test = test;
		iterNum = test.iterNum / test.threadsNum;
	}

	protected abstract void testScenario();

	public void run()
	{
		testScenario();
	}
}
