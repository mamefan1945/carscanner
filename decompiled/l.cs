using System.IO;
using CarScannerMaui.Common;

[BabelRename]
internal class l
{
	public const uint kTopValue = 16777216u;

	public uint a;

	public uint b;

	public Stream c;

	public void a(Stream stream)
	{
		this.c = stream;
		this.b = 0u;
		this.a = uint.MaxValue;
		for (int num = 0; num < 5; num++)
		{
			this.b = (this.b << 8) | (byte)this.c.ReadByte();
		}
	}

	public void b()
	{
		this.c = null;
	}

	public void c()
	{
		this.c.Close();
	}

	public void d()
	{
		while (this.a < 16777216)
		{
			this.b = (this.b << 8) | (byte)this.c.ReadByte();
			this.a <<= 8;
		}
	}

	public void e()
	{
		if (this.a < 16777216)
		{
			this.b = (this.b << 8) | (byte)this.c.ReadByte();
			this.a <<= 8;
		}
	}

	public uint f(uint total)
	{
		return this.b / (this.a /= total);
	}

	public void g(uint start, uint size, uint total)
	{
		this.b -= start * this.a;
		this.a *= size;
		d();
	}

	public uint h(int numTotalBits)
	{
		uint num = this.a;
		uint num2 = this.b;
		uint num3 = 0u;
		for (int num4 = numTotalBits; num4 > 0; num4--)
		{
			num >>= 1;
			uint num5 = num2 - num >> 31;
			num2 -= num & (num5 - 1);
			num3 = (num3 << 1) | (1 - num5);
			if (num < 16777216)
			{
				num2 = (num2 << 8) | (byte)this.c.ReadByte();
				num <<= 8;
			}
		}
		this.a = num;
		this.b = num2;
		return num3;
	}

	public uint i(uint size0, int numTotalBits)
	{
		uint num = (this.a >> numTotalBits) * size0;
		uint result;
		if (this.b < num)
		{
			result = 0u;
			this.a = num;
		}
		else
		{
			result = 1u;
			this.b -= num;
			this.a -= num;
		}
		d();
		return result;
	}
}
