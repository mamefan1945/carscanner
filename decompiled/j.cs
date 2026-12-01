using System.IO;
using CarScannerMaui.Common;

[BabelRename]
public class j
{
	private byte[] m_a;

	private uint m_b;

	private uint m_c;

	private Stream m_d;

	private ulong m_e;

	public j(uint bufferSize)
	{
		this.m_a = new byte[bufferSize];
		this.m_c = bufferSize;
	}

	public void a(Stream stream)
	{
		this.m_d = stream;
	}

	public void b()
	{
		this.m_d.Flush();
	}

	public void c()
	{
		this.m_d.Close();
	}

	public void d()
	{
		this.m_d = null;
	}

	public void e()
	{
		this.m_e = 0uL;
		this.m_b = 0u;
	}

	public void f(byte b)
	{
		this.m_a[this.m_b++] = b;
		if (this.m_b >= this.m_c)
		{
			g();
		}
	}

	public void g()
	{
		if (this.m_b != 0)
		{
			this.m_d.Write(this.m_a, 0, (int)this.m_b);
			this.m_b = 0u;
		}
	}

	public ulong h()
	{
		return this.m_e + this.m_b;
	}
}
