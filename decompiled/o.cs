using CarScannerMaui.Common;

[BabelRename]
internal struct o(int numBitLevels)
{
	private m[] m_a = new m[1 << numBitLevels];

	private int m_b = numBitLevels;

	public void a()
	{
		for (uint num = 1u; num < 1 << this.m_b; num++)
		{
			this.m_a[num].a();
		}
	}

	public void b(k rangeEncoder, uint symbol)
	{
		uint num = 1u;
		int num2 = this.m_b;
		while (num2 > 0)
		{
			num2--;
			uint num3 = (symbol >> num2) & 1;
			this.m_a[num].c(rangeEncoder, num3);
			num = (num << 1) | num3;
		}
	}

	public void c(k rangeEncoder, uint symbol)
	{
		uint num = 1u;
		for (uint num2 = 0u; num2 < this.m_b; num2++)
		{
			uint num3 = symbol & 1;
			this.m_a[num].c(rangeEncoder, num3);
			num = (num << 1) | num3;
			symbol >>= 1;
		}
	}

	public uint d(uint symbol)
	{
		uint num = 0u;
		uint num2 = 1u;
		int num3 = this.m_b;
		while (num3 > 0)
		{
			num3--;
			uint num4 = (symbol >> num3) & 1;
			num += this.m_a[num2].d(num4);
			num2 = (num2 << 1) + num4;
		}
		return num;
	}

	public uint e(uint symbol)
	{
		uint num = 0u;
		uint num2 = 1u;
		for (int num3 = this.m_b; num3 > 0; num3--)
		{
			uint num4 = symbol & 1;
			symbol >>= 1;
			num += this.m_a[num2].d(num4);
			num2 = (num2 << 1) | num4;
		}
		return num;
	}

	public static uint f(m[] Models, uint startIndex, int NumBitLevels, uint symbol)
	{
		uint num = 0u;
		uint num2 = 1u;
		for (int num3 = NumBitLevels; num3 > 0; num3--)
		{
			uint num4 = symbol & 1;
			symbol >>= 1;
			num += Models[startIndex + num2].d(num4);
			num2 = (num2 << 1) | num4;
		}
		return num;
	}

	public static void g(m[] Models, uint startIndex, k rangeEncoder, int NumBitLevels, uint symbol)
	{
		uint num = 1u;
		for (int num2 = 0; num2 < NumBitLevels; num2++)
		{
			uint num3 = symbol & 1;
			Models[startIndex + num].c(rangeEncoder, num3);
			num = (num << 1) | num3;
			symbol >>= 1;
		}
	}
}
