using CarScannerMaui.Common;

[BabelRename]
internal abstract class p
{
	[BabelRename]
	public struct a
	{
		public uint a;

		public void a()
		{
			this.a = 0u;
		}

		public void b()
		{
			if (this.a < 4)
			{
				this.a = 0u;
			}
			else if (this.a < 10)
			{
				this.a -= 3u;
			}
			else
			{
				this.a -= 6u;
			}
		}

		public void c()
		{
			this.a = ((this.a < 7) ? 7u : 10u);
		}

		public void d()
		{
			this.a = ((this.a < 7) ? 8u : 11u);
		}

		public void e()
		{
			this.a = ((this.a < 7) ? 9u : 11u);
		}

		public bool f()
		{
			return this.a < 7;
		}
	}

	public const uint kNumRepDistances = 4u;

	public const uint kNumStates = 12u;

	public const int kNumPosSlotBits = 6;

	public const int kDicLogSizeMin = 0;

	public const int kNumLenToPosStatesBits = 2;

	public const uint kNumLenToPosStates = 4u;

	public const uint kMatchMinLen = 2u;

	public const int kNumAlignBits = 4;

	public const uint kAlignTableSize = 16u;

	public const uint kAlignMask = 15u;

	public const uint kStartPosModelIndex = 4u;

	public const uint kEndPosModelIndex = 14u;

	public const uint kNumPosModels = 10u;

	public const uint kNumFullDistances = 128u;

	public const uint kNumLitPosStatesBitsEncodingMax = 4u;

	public const uint kNumLitContextBitsMax = 8u;

	public const int kNumPosStatesBitsMax = 4;

	public const uint kNumPosStatesMax = 16u;

	public const int kNumPosStatesBitsEncodingMax = 4;

	public const uint kNumPosStatesEncodingMax = 16u;

	public const int kNumLowLenBits = 3;

	public const int kNumMidLenBits = 3;

	public const int kNumHighLenBits = 8;

	public const uint kNumLowLenSymbols = 8u;

	public const uint kNumMidLenSymbols = 8u;

	public const uint kNumLenSymbols = 272u;

	public const uint kMatchMaxLen = 273u;

	public static uint a(uint len)
	{
		len -= 2;
		if (len < 4)
		{
			return len;
		}
		return 3u;
	}
}
