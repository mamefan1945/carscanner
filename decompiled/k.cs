using System.IO;
using CarScannerMaui.Common;

[BabelRename]
internal class k
{
	public const uint kTopValue = 16777216u;

	private Stream m_a;

	public ulong b;

	public uint c;

	private uint m_d;

	private byte m_e;

	private long m_f;

	public void a(Stream stream)
	{
		this.m_a = stream;
	}

	public void b()
	{
		this.m_a = null;
	}

	public void c()
	{
		this.m_f = this.m_a.Position;
		this.b = 0uL;
		this.c = uint.MaxValue;
		this.m_d = 1u;
		this.m_e = 0;
	}

	public void d()
	{
		for (int num = 0; num < 5; num++)
		{
			h();
		}
	}

	public void e()
	{
		this.m_a.Flush();
	}

	public void f()
	{
		this.m_a.Close();
	}

	public void g(uint start, uint size, uint total)
	{
		this.b += start * (this.c /= total);
		this.c *= size;
		while (this.c < 16777216)
		{
			this.c <<= 8;
			h();
		}
	}

	public void h()
	{
		if ((uint)this.b < 4278190080u || (int)(this.b >> 32) == 1)
		{
			byte b2 = this.m_e;
			do
			{
				this.m_a.WriteByte((byte)(b2 + (this.b >> 32)));
				b2 = byte.MaxValue;
			}
			while (--this.m_d != 0);
			this.m_e = (byte)((uint)this.b >> 24);
		}
		this.m_d++;
		this.b = (uint)((int)this.b << 8);
	}

	public void i(uint v, int numTotalBits)
	{
		for (int num = numTotalBits - 1; num >= 0; num--)
		{
			this.c >>= 1;
			if (((v >> num) & 1) == 1)
			{
				this.b += this.c;
			}
			if (this.c < 16777216)
			{
				this.c <<= 8;
				h();
			}
		}
	}

	public void j(uint size0, int numTotalBits, uint symbol)
	{
		uint num = (this.c >> numTotalBits) * size0;
		if (symbol == 0)
		{
			this.c = num;
		}
		else
		{
			this.b += num;
			this.c -= num;
		}
		while (this.c < 16777216)
		{
			this.c <<= 8;
			h();
		}
	}

	public long k()
	{
		return this.m_d + this.m_a.Position - this.m_f + 4;
	}
}
