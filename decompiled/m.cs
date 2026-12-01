using CarScannerMaui.Common;

[BabelRename]
internal struct m
{
	public const int kNumBitModelTotalBits = 11;

	public const uint kBitModelTotal = 2048u;

	private const int kNumMoveBits = 5;

	private const int kNumMoveReducingBits = 2;

	public const int kNumBitPriceShiftBits = 6;

	private uint m_a;

	private static uint[] ProbPrices;

	public void a()
	{
		this.m_a = 1024u;
	}

	public void b(uint symbol)
	{
		if (symbol == 0)
		{
			this.m_a += 2048 - this.m_a >> 5;
		}
		else
		{
			this.m_a -= this.m_a >> 5;
		}
	}

	public void c(k encoder, uint symbol)
	{
		uint num = (encoder.c >> 11) * this.m_a;
		if (symbol == 0)
		{
			encoder.c = num;
			this.m_a += 2048 - this.m_a >> 5;
		}
		else
		{
			encoder.b += num;
			encoder.c -= num;
			this.m_a -= this.m_a >> 5;
		}
		if (encoder.c < 16777216)
		{
			encoder.c <<= 8;
			encoder.h();
		}
	}

	static m()
	{
		ProbPrices = new uint[512];
		for (int num = 8; num >= 0; num--)
		{
			int num2 = 1 << 9 - num - 1;
			uint num3 = (uint)(1 << 9 - num);
			for (uint num4 = (uint)num2; num4 < num3; num4++)
			{
				ProbPrices[num4] = (uint)(num << 6) + (num3 - num4 << 6 >> 9 - num - 1);
			}
		}
	}

	public uint d(uint symbol)
	{
		return ProbPrices[(((this.m_a - symbol) ^ (int)(0 - symbol)) & 0x7FF) >> 2];
	}

	public uint e()
	{
		return ProbPrices[this.m_a >> 2];
	}

	public uint f()
	{
		return ProbPrices[2048 - this.m_a >> 2];
	}
}
