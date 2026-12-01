namespace SevenZip.Compression.RangeCoder;

internal struct BitTreeDecoder(int numBitLevels)
{
	private n[] Models = new n[1 << numBitLevels];

	private int NumBitLevels = numBitLevels;

	public void Init()
	{
		for (uint num = 1u; num < 1 << NumBitLevels; num++)
		{
			Models[num].b();
		}
	}

	public uint Decode(l rangeDecoder)
	{
		uint num = 1u;
		for (int num2 = NumBitLevels; num2 > 0; num2--)
		{
			num = (num << 1) + Models[num].c(rangeDecoder);
		}
		return num - (uint)(1 << NumBitLevels);
	}

	public uint ReverseDecode(l rangeDecoder)
	{
		uint num = 1u;
		uint num2 = 0u;
		for (int num3 = 0; num3 < NumBitLevels; num3++)
		{
			uint num4 = Models[num].c(rangeDecoder);
			num <<= 1;
			num += num4;
			num2 |= num4 << num3;
		}
		return num2;
	}

	public static uint ReverseDecode(n[] Models, uint startIndex, l rangeDecoder, int NumBitLevels)
	{
		uint num = 1u;
		uint num2 = 0u;
		for (int num3 = 0; num3 < NumBitLevels; num3++)
		{
			uint num4 = Models[startIndex + num].c(rangeDecoder);
			num <<= 1;
			num += num4;
			num2 |= num4 << num3;
		}
		return num2;
	}
}
