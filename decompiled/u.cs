using System.IO;
using CarScannerMaui.Common;

[BabelRename]
public class u
{
	public byte[] m;

	private Stream n;

	private uint o;

	private bool p;

	private uint q;

	public uint r;

	public uint s;

	public uint t;

	private uint u;

	private uint v;

	public uint w;

	public void a()
	{
		uint num = r + t - u;
		if (num != 0)
		{
			num--;
		}
		uint num2 = r + w - num;
		for (uint num3 = 0u; num3 < num2; num3++)
		{
			m[num3] = m[num + num3];
		}
		r -= num;
	}

	public virtual void ReadBlock()
	{
		if (p)
		{
			return;
		}
		while (true)
		{
			int num = (int)(0 - r + s - w);
			if (num == 0)
			{
				return;
			}
			int num2 = n.Read(m, (int)(r + w), num);
			if (num2 == 0)
			{
				break;
			}
			w += (uint)num2;
			if (w >= t + v)
			{
				o = w - v;
			}
		}
		o = w;
		if (r + o > q)
		{
			o = q - r;
		}
		p = true;
	}

	private void b()
	{
		m = null;
	}

	public void c(uint keepSizeBefore, uint keepSizeAfter, uint keepSizeReserv)
	{
		u = keepSizeBefore;
		v = keepSizeAfter;
		uint num = keepSizeBefore + keepSizeAfter + keepSizeReserv;
		if (m == null || s != num)
		{
			b();
			s = num;
			m = new byte[s];
		}
		q = s - keepSizeAfter;
	}

	public void d(Stream stream)
	{
		n = stream;
	}

	public void e()
	{
		n = null;
	}

	public void f()
	{
		r = 0u;
		t = 0u;
		w = 0u;
		p = false;
		ReadBlock();
	}

	public void g()
	{
		t++;
		if (t > o)
		{
			if (r + t > q)
			{
				a();
			}
			ReadBlock();
		}
	}

	public byte h(int index)
	{
		return m[r + t + index];
	}

	public uint i(int index, uint distance, uint limit)
	{
		if (p && t + index + limit > w)
		{
			limit = w - (uint)(int)(t + index);
		}
		distance++;
		uint num = r + t + (uint)index;
		uint num2;
		for (num2 = 0u; num2 < limit && m[num + num2] == m[num + num2 - distance]; num2++)
		{
		}
		return num2;
	}

	public uint j()
	{
		return w - t;
	}

	public void k(int subValue)
	{
		r += (uint)subValue;
		o -= (uint)subValue;
		t -= (uint)subValue;
		w -= (uint)subValue;
	}
}
