using System;

namespace org.mariuszgromada.math.mxparser.mathcollection;

[CLSCompliant(true)]
public class PrimesCache
{
	public const int DEFAULT_MAX_NUM_IN_CACHE = 10000000;

	public const bool CACHE_EMPTY = false;

	public const bool CACHING_FINISHED = true;

	public const int IS_PRIME = 1;

	public const int IS_NOT_PRIME = 0;

	public const int NOT_IN_CACHE = -1;

	internal int maxNumInCache;

	internal int numberOfPrimes;

	internal double computingTime;

	internal bool cacheStatus;

	internal bool[] isPrime;

	private bool initSuccessful;

	private void EratosthenesSieve()
	{
		long num = mXparser.currentTimeMillis();
		try
		{
			int num2 = maxNumInCache + 1;
			if (num2 <= 0)
			{
				numberOfPrimes = 0;
				maxNumInCache = 0;
				initSuccessful = false;
				long num3 = mXparser.currentTimeMillis();
				computingTime = (double)(num3 - num) / 1000.0;
				return;
			}
			isPrime = new bool[num2];
			numberOfPrimes = 0;
			isPrime[0] = false;
			isPrime[1] = false;
			for (int i = 2; i <= maxNumInCache; i++)
			{
				isPrime[i] = true;
			}
			for (int j = 2; j * j <= maxNumInCache; j++)
			{
				if (isPrime[j])
				{
					for (int k = j; j * k <= maxNumInCache; k++)
					{
						isPrime[j * k] = false;
					}
				}
			}
			initSuccessful = true;
		}
		catch (OutOfMemoryException)
		{
			initSuccessful = false;
		}
		finally
		{
			long num4 = mXparser.currentTimeMillis();
			computingTime = (double)(num4 - num) / 1000.0;
		}
	}

	private void countPrimes()
	{
		for (int i = 0; i <= maxNumInCache; i++)
		{
			if (isPrime[i])
			{
				numberOfPrimes++;
			}
		}
	}

	public PrimesCache()
	{
		initSuccessful = false;
		cacheStatus = false;
		maxNumInCache = 10000000;
		EratosthenesSieve();
		if (initSuccessful)
		{
			countPrimes();
			cacheStatus = true;
		}
		else
		{
			maxNumInCache = 0;
			numberOfPrimes = 0;
		}
	}

	public PrimesCache(int maxNumInCache)
	{
		if (maxNumInCache > 2)
		{
			this.maxNumInCache = maxNumInCache;
		}
		else
		{
			this.maxNumInCache = 10000000;
		}
		initSuccessful = false;
		cacheStatus = false;
		maxNumInCache = 10000000;
		EratosthenesSieve();
		if (initSuccessful)
		{
			countPrimes();
			cacheStatus = true;
		}
		else
		{
			maxNumInCache = 0;
			numberOfPrimes = 0;
		}
	}

	public double getComputingTime()
	{
		return computingTime;
	}

	public bool getCacheStatus()
	{
		return cacheStatus;
	}

	public int getNumberOfPrimes()
	{
		return numberOfPrimes;
	}

	public int getMaxNumInCache()
	{
		return maxNumInCache;
	}

	public int primeTest(int n)
	{
		if (n <= 1)
		{
			return 0;
		}
		if (n <= maxNumInCache && (cacheStatus = true))
		{
			if (isPrime[n])
			{
				return 1;
			}
			return 0;
		}
		return -1;
	}

	public bool isInitSuccessful()
	{
		return initSuccessful;
	}

	private bool[] getPrimes()
	{
		return isPrime;
	}
}
