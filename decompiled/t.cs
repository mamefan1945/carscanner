using System;
using System.IO;
using CarScannerMaui.Common;

[BabelRename]
public class t : u, s, r
{
	private new uint m_a;

	private uint m_b;

	private new uint m_c;

	private new uint[] m_d;

	private new uint[] m_e;

	private new uint f = 255u;

	private new uint g;

	private new uint h;

	private new bool i = true;

	private const uint kHash2Size = 1024u;

	private const uint kHash3Size = 65536u;

	private const uint kBT2HashSize = 65536u;

	private const uint kStartMaxLen = 1u;

	private const uint kHash3Offset = 1024u;

	private const uint kEmptyHashValue = 0u;

	private const uint kMaxValForNormalize = 2147483647u;

	private new uint j;

	private new uint k = 4u;

	private uint l = 66560u;

	public void a(int numHashBytes)
	{
		i = numHashBytes > 2;
		if (i)
		{
			j = 0u;
			k = 4u;
			l = 66560u;
		}
		else
		{
			j = 2u;
			k = 3u;
			l = 0u;
		}
	}

	public void SetStream(Stream stream)
	{
		d(stream);
	}

	public void ReleaseStream()
	{
		e();
	}

	public void Init()
	{
		f();
		for (uint num = 0u; num < h; num++)
		{
			this.m_e[num] = 0u;
		}
		this.m_a = 0u;
		k(-1);
	}

	public void b()
	{
		if (++this.m_a >= this.m_b)
		{
			this.m_a = 0u;
		}
		g();
		if (t == int.MaxValue)
		{
			d();
		}
	}

	public byte GetIndexByte(int index)
	{
		return h(index);
	}

	public uint GetMatchLen(int index, uint distance, uint limit)
	{
		return i(index, distance, limit);
	}

	public uint GetNumAvailableBytes()
	{
		return j();
	}

	public void Create(uint historySize, uint keepAddBufferBefore, uint matchMaxLen, uint keepAddBufferAfter)
	{
		if (historySize > 2147483391)
		{
			throw new Exception();
		}
		f = 16 + (matchMaxLen >> 1);
		uint keepSizeReserv = (historySize + keepAddBufferBefore + matchMaxLen + keepAddBufferAfter) / 2 + 256;
		c(historySize + keepAddBufferBefore, matchMaxLen + keepAddBufferAfter, keepSizeReserv);
		this.m_c = matchMaxLen;
		uint num = historySize + 1;
		if (this.m_b != num)
		{
			this.m_d = new uint[(this.m_b = num) * 2];
		}
		uint num2 = 65536u;
		if (i)
		{
			num2 = historySize - 1;
			num2 |= num2 >> 1;
			num2 |= num2 >> 2;
			num2 |= num2 >> 4;
			num2 |= num2 >> 8;
			num2 >>= 1;
			num2 |= 0xFFFF;
			if (num2 > 16777216)
			{
				num2 >>= 1;
			}
			g = num2;
			num2++;
			num2 += l;
		}
		if (num2 != h)
		{
			this.m_e = new uint[h = num2];
		}
	}

	public uint GetMatches(uint[] distances)
	{
		uint num;
		if (t + this.m_c <= w)
		{
			num = this.m_c;
		}
		else
		{
			num = w - t;
			if (num < k)
			{
				b();
				return 0u;
			}
		}
		uint num2 = 0u;
		uint num3 = ((t > this.m_b) ? (t - this.m_b) : 0u);
		uint num4 = r + t;
		uint num5 = 1u;
		uint num6 = 0u;
		uint num7 = 0u;
		uint num10;
		if (i)
		{
			uint num8 = global::b.Table[m[num4]] ^ m[num4 + 1];
			num6 = num8 & 0x3FF;
			int num9 = (int)num8 ^ (m[num4 + 2] << 8);
			num7 = (uint)(num9 & 0xFFFF);
			num10 = ((uint)num9 ^ (global::b.Table[m[num4 + 3]] << 5)) & g;
		}
		else
		{
			num10 = (uint)(m[num4] ^ (m[num4 + 1] << 8));
		}
		uint num11 = this.m_e[l + num10];
		if (i)
		{
			uint num12 = this.m_e[num6];
			uint num13 = this.m_e[1024 + num7];
			this.m_e[num6] = t;
			this.m_e[1024 + num7] = t;
			if (num12 > num3 && m[r + num12] == m[num4])
			{
				num5 = (distances[num2++] = 2u);
				distances[num2++] = t - num12 - 1;
			}
			if (num13 > num3 && m[r + num13] == m[num4])
			{
				if (num13 == num12)
				{
					num2 -= 2;
				}
				num5 = (distances[num2++] = 3u);
				distances[num2++] = t - num13 - 1;
				num12 = num13;
			}
			if (num2 != 0 && num12 == num11)
			{
				num2 -= 2;
				num5 = 1u;
			}
		}
		this.m_e[l + num10] = t;
		uint num14 = (this.m_a << 1) + 1;
		uint num15 = this.m_a << 1;
		uint val2;
		uint val = (val2 = j);
		if (j != 0 && num11 > num3 && m[r + num11 + j] != m[num4 + j])
		{
			num5 = (distances[num2++] = j);
			distances[num2++] = t - num11 - 1;
		}
		uint num16 = f;
		while (true)
		{
			if (num11 <= num3 || num16-- == 0)
			{
				this.m_d[num14] = (this.m_d[num15] = 0u);
				break;
			}
			uint num17 = t - num11;
			uint num18 = ((num17 <= this.m_a) ? (this.m_a - num17) : (this.m_a - num17 + this.m_b)) << 1;
			uint num19 = r + num11;
			uint num20 = Math.Min(val, val2);
			if (m[num19 + num20] == m[num4 + num20])
			{
				while (++num20 != num && m[num19 + num20] == m[num4 + num20])
				{
				}
				if (num5 < num20)
				{
					num5 = (distances[num2++] = num20);
					distances[num2++] = num17 - 1;
					if (num20 == num)
					{
						this.m_d[num15] = this.m_d[num18];
						this.m_d[num14] = this.m_d[num18 + 1];
						break;
					}
				}
			}
			if (m[num19 + num20] < m[num4 + num20])
			{
				this.m_d[num15] = num11;
				num15 = num18 + 1;
				num11 = this.m_d[num15];
				val2 = num20;
			}
			else
			{
				this.m_d[num14] = num11;
				num14 = num18;
				num11 = this.m_d[num14];
				val = num20;
			}
		}
		b();
		return num2;
	}

	public void Skip(uint num)
	{
		do
		{
			uint num2;
			if (t + this.m_c <= w)
			{
				num2 = this.m_c;
			}
			else
			{
				num2 = w - t;
				if (num2 < k)
				{
					b();
					continue;
				}
			}
			uint num3 = ((t > this.m_b) ? (t - this.m_b) : 0u);
			uint num4 = r + t;
			uint num9;
			if (i)
			{
				uint num5 = global::b.Table[m[num4]] ^ m[num4 + 1];
				uint num6 = num5 & 0x3FF;
				this.m_e[num6] = t;
				int num7 = (int)num5 ^ (m[num4 + 2] << 8);
				uint num8 = (uint)(num7 & 0xFFFF);
				this.m_e[1024 + num8] = t;
				num9 = ((uint)num7 ^ (global::b.Table[m[num4 + 3]] << 5)) & g;
			}
			else
			{
				num9 = (uint)(m[num4] ^ (m[num4 + 1] << 8));
			}
			uint num10 = this.m_e[l + num9];
			this.m_e[l + num9] = t;
			uint num11 = (this.m_a << 1) + 1;
			uint num12 = this.m_a << 1;
			uint val2;
			uint val = (val2 = j);
			uint num13 = f;
			while (true)
			{
				if (num10 <= num3 || num13-- == 0)
				{
					this.m_d[num11] = (this.m_d[num12] = 0u);
					break;
				}
				uint num14 = t - num10;
				uint num15 = ((num14 <= this.m_a) ? (this.m_a - num14) : (this.m_a - num14 + this.m_b)) << 1;
				uint num16 = r + num10;
				uint num17 = Math.Min(val, val2);
				if (m[num16 + num17] == m[num4 + num17])
				{
					while (++num17 != num2 && m[num16 + num17] == m[num4 + num17])
					{
					}
					if (num17 == num2)
					{
						this.m_d[num12] = this.m_d[num15];
						this.m_d[num11] = this.m_d[num15 + 1];
						break;
					}
				}
				if (m[num16 + num17] < m[num4 + num17])
				{
					this.m_d[num12] = num10;
					num12 = num15 + 1;
					num10 = this.m_d[num12];
					val2 = num17;
				}
				else
				{
					this.m_d[num11] = num10;
					num11 = num15;
					num10 = this.m_d[num11];
					val = num17;
				}
			}
			b();
		}
		while (--num != 0);
	}

	private void c(uint[] items, uint numItems, uint subValue)
	{
		for (uint num = 0u; num < numItems; num++)
		{
			uint num2 = items[num];
			num2 = ((num2 > subValue) ? (num2 - subValue) : 0u);
			items[num] = num2;
		}
	}

	private void d()
	{
		uint subValue = t - this.m_b;
		c(this.m_d, this.m_b * 2, subValue);
		c(this.m_e, h, subValue);
		k((int)subValue);
	}

	public void e(uint cutValue)
	{
		f = cutValue;
	}
}
