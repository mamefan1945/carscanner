using System.IO;
using CarScannerMaui.Common;

[BabelRename]
public class i
{
	private byte[] m_a;

	private uint m_b;

	private uint m_c;

	private uint m_d;

	private Stream m_e;

	private bool m_f;

	private ulong g;

	public i(uint bufferSize)
	{
		this.m_a = new byte[bufferSize];
		this.m_d = bufferSize;
	}

	public void a(Stream stream)
	{
		this.m_e = stream;
		g = 0uL;
		this.m_c = 0u;
		this.m_b = 0u;
		this.m_f = false;
	}

	public bool b()
	{
		if (this.m_f)
		{
			return false;
		}
		g += this.m_b;
		int num = this.m_e.Read(this.m_a, 0, (int)this.m_d);
		this.m_b = 0u;
		this.m_c = (uint)num;
		this.m_f = num == 0;
		return !this.m_f;
	}

	public void c()
	{
		this.m_e = null;
	}

	public bool d(byte b)
	{
		if (this.m_b >= this.m_c && !this.b())
		{
			return false;
		}
		b = this.m_a[this.m_b++];
		return true;
	}

	public byte e()
	{
		if (this.m_b >= this.m_c && !b())
		{
			return byte.MaxValue;
		}
		return this.m_a[this.m_b++];
	}

	public ulong f()
	{
		return g + this.m_b;
	}
}
