using System;

namespace org.mariuszgromada.math.mxparser.regressiontesting;

internal class PerformanceTestResult
{
	internal long startTime;

	internal long endTime;

	internal int iterNum;

	internal double computingTimeSec;

	internal long iterPerSec;

	internal int Id;

	internal int threadsNum;

	internal string description;

	internal string exprStr;

	internal PerformanceTestResult(int threadsNum)
	{
		this.threadsNum = threadsNum;
	}

	internal void testInit()
	{
		startTime = mXparser.currentTimeMillis();
	}

	internal void testClose()
	{
		endTime = mXparser.currentTimeMillis();
		computingTimeSec = (double)(endTime - startTime) / 1000.0;
		iterPerSec = (long)Math.Round((double)iterNum / computingTimeSec);
		mXparser.consolePrintln("(threads = " + threadsNum + ") test - " + Id + "; " + exprStr + "; " + iterPerSec + "; " + computingTimeSec + "; " + iterNum + "; " + description);
	}
}
