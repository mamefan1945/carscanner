using System.IO;
using CarScannerMaui.Common;

[BabelRename]
public class v
{
	private byte[] m_a;

	private uint m_b;

	private uint m_c;

	private uint m_d;

	private Stream m_e;

	public uint f;

	public void a(uint windowSize)
	{
		if (this.m_c != windowSize)
		{
			this.m_a = new byte[windowSize];
		}
		this.m_c = windowSize;
		this.m_b = 0u;
		this.m_d = 0u;
	}

	public void b(Stream stream, bool solid)
	{
		d();
		this.m_e = stream;
		if (!solid)
		{
			this.m_d = 0u;
			this.m_b = 0u;
			this.f = 0u;
		}
	}

	public bool c(Stream stream)
	{
		long length = stream.Length;
		uint num = (this.f = (uint)((length < this.m_c) ? length : this.m_c));
		stream.Position = length - num;
		this.m_d = (this.m_b = 0u);
		while (num != 0)
		{
			uint num2 = this.m_c - this.m_b;
			if (num < num2)
			{
				num2 = num;
			}
			int num3 = stream.Read(this.m_a, (int)this.m_b, (int)num2);
			if (num3 == 0)
			{
				return false;
			}
			num -= (uint)num3;
			this.m_b += (uint)num3;
			this.m_d += (uint)num3;
			if (this.m_b == this.m_c)
			{
				this.m_d = (this.m_b = 0u);
			}
		}
		return true;
	}

	public void d()
	{
		e();
		this.m_e = null;
	}

	public void e()
	{
		uint num = this.m_b - this.m_d;
		if (num != 0)
		{
			this.m_e.Write(this.m_a, (int)this.m_d, (int)num);
			if (this.m_b >= this.m_c)
			{
				this.m_b = 0u;
			}
			this.m_d = this.m_b;
		}
	}

	public void f(uint distance, uint len)
	{
		uint num = this.m_b - distance - 1;
		if (num >= this.m_c)
		{
			num += this.m_c;
		}
		while (len != 0)
		{
			if (num >= this.m_c)
			{
				num = 0u;
			}
			this.m_a[this.m_b++] = this.m_a[num++];
			if (this.m_b >= this.m_c)
			{
				e();
			}
			len--;
		}
	}

	public void g(byte b)
	{
		this.m_a[this.m_b++] = b;
		if (this.m_b >= this.m_c)
		{
			e();
		}
	}

	public byte h(uint distance)
	{
		uint num = this.m_b - distance - 1;
		if (num >= this.m_c)
		{
			num += this.m_c;
		}
		return this.m_a[num];
	}
}
