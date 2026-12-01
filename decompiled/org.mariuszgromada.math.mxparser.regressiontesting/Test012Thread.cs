namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class Test012Thread : TestThread
{
	internal Test012Thread(PerformanceTestResult test)
		: base(test)
	{
	}

	protected override void testScenario()
	{
		Argument argument = new Argument("x");
		Argument argument2 = new Argument("y");
		Function function = new Function("f(x,y)=3*x+4*y");
		Expression expression = new Expression(test.exprStr, function, argument, argument2);
		for (int i = 0; i <= iterNum; i++)
		{
			if (mXparser.isCurrentCalculationCancelled())
			{
				break;
			}
			argument.setArgumentValue(i);
			argument2.setArgumentValue(i);
			expression.calculate();
		}
	}
}
