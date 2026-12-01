using CarScannerMaui.Common;

[BabelRename]
internal struct n
{
	public const int kNumBitModelTotalBits = 11;

	public const uint kBitModelTotal = 2048u;

	private const int kNumMoveBits = 5;

	private uint m_a;

	public void a(int numMoveBits, uint symbol)
	{
		if (symbol == 0)
		{
			this.m_a += 2048 - this.m_a >> numMoveBits;
		}
		else
		{
			this.m_a -= this.m_a >> numMoveBits;
		}
	}

	public void b()
	{
		this.m_a = 1024u;
	}

	public uint c(l rangeDecoder)
	{
		uint num = (rangeDecoder.a >> 11) * this.m_a;
		if (rangeDecoder.b < num)
		{
			rangeDecoder.a = num;
			this.m_a += 2048 - this.m_a >> 5;
			if (rangeDecoder.a < 16777216)
			{
				rangeDecoder.b = (rangeDecoder.b << 8) | (byte)rangeDecoder.c.ReadByte();
				rangeDecoder.a <<= 8;
			}
			return 0u;
		}
		rangeDecoder.a -= num;
		rangeDecoder.b -= num;
		this.m_a -= this.m_a >> 5;
		if (rangeDecoder.a < 16777216)
		{
			rangeDecoder.b = (rangeDecoder.b << 8) | (byte)rangeDecoder.c.ReadByte();
			rangeDecoder.a <<= 8;
		}
		return 1u;
	}
}
