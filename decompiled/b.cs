using CarScannerMaui.Common;

[BabelRename]
internal class b
{
	public static readonly uint[] Table;

	private uint m_a = uint.MaxValue;

	static b()
	{
		Table = new uint[256];
		for (uint num = 0u; num < 256; num++)
		{
			uint num2 = num;
			for (int num3 = 0; num3 < 8; num3++)
			{
				num2 = (((num2 & 1) == 0) ? (num2 >> 1) : ((num2 >> 1) ^ 0xEDB88320u));
			}
			Table[num] = num2;
		}
	}

	public void a()
	{
		this.m_a = uint.MaxValue;
	}

	public void b(byte b)
	{
		this.m_a = Table[(byte)this.m_a ^ b] ^ (this.m_a >> 8);
	}

	public void c(byte[] data, uint offset, uint size)
	{
		for (uint num = 0u; num < size; num++)
		{
			this.m_a = Table[(byte)this.m_a ^ data[offset + num]] ^ (this.m_a >> 8);
		}
	}

	public uint d()
	{
		return this.m_a ^ 0xFFFFFFFFu;
	}

	private static uint e(byte[] data, uint offset, uint size)
	{
		b b2 = new b();
		b2.c(data, offset, size);
		return b2.d();
	}

	private static bool f(uint digest, byte[] data, uint offset, uint size)
	{
		return e(data, offset, size) == digest;
	}
}
