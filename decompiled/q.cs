using System;
using System.IO;
using CarScannerMaui.Common;
using SevenZip.Compression.RangeCoder;

[BabelRename]
public class q : f, h
{
	private class LenDecoder
	{
		private n m_Choice;

		private n m_Choice2;

		private BitTreeDecoder[] m_LowCoder = new BitTreeDecoder[16];

		private BitTreeDecoder[] m_MidCoder = new BitTreeDecoder[16];

		private BitTreeDecoder m_HighCoder = new BitTreeDecoder(8);

		private uint m_NumPosStates;

		public void Create(uint numPosStates)
		{
			for (uint num = m_NumPosStates; num < numPosStates; num++)
			{
				m_LowCoder[num] = new BitTreeDecoder(3);
				m_MidCoder[num] = new BitTreeDecoder(3);
			}
			m_NumPosStates = numPosStates;
		}

		public void Init()
		{
			m_Choice.b();
			for (uint num = 0u; num < m_NumPosStates; num++)
			{
				m_LowCoder[num].Init();
				m_MidCoder[num].Init();
			}
			m_Choice2.b();
			m_HighCoder.Init();
		}

		public uint Decode(l rangeDecoder, uint posState)
		{
			if (m_Choice.c(rangeDecoder) == 0)
			{
				return m_LowCoder[posState].Decode(rangeDecoder);
			}
			uint num = 8u;
			if (m_Choice2.c(rangeDecoder) == 0)
			{
				return num + m_MidCoder[posState].Decode(rangeDecoder);
			}
			num += 8;
			return num + m_HighCoder.Decode(rangeDecoder);
		}
	}

	private class LiteralDecoder
	{
		private struct Decoder2
		{
			private n[] m_Decoders;

			public void Create()
			{
				m_Decoders = new n[768];
			}

			public void Init()
			{
				for (int num = 0; num < 768; num++)
				{
					m_Decoders[num].b();
				}
			}

			public byte DecodeNormal(l rangeDecoder)
			{
				uint num = 1u;
				do
				{
					num = (num << 1) | m_Decoders[num].c(rangeDecoder);
				}
				while (num < 256);
				return (byte)num;
			}

			public byte DecodeWithMatchByte(l rangeDecoder, byte matchByte)
			{
				uint num = 1u;
				do
				{
					uint num2 = (uint)((matchByte >> 7) & 1);
					matchByte <<= 1;
					uint num3 = m_Decoders[(1 + num2 << 8) + num].c(rangeDecoder);
					num = (num << 1) | num3;
					if (num2 != num3)
					{
						while (num < 256)
						{
							num = (num << 1) | m_Decoders[num].c(rangeDecoder);
						}
						break;
					}
				}
				while (num < 256);
				return (byte)num;
			}
		}

		private Decoder2[] m_Coders;

		private int m_NumPrevBits;

		private int m_NumPosBits;

		private uint m_PosMask;

		public void Create(int numPosBits, int numPrevBits)
		{
			if (m_Coders == null || m_NumPrevBits != numPrevBits || m_NumPosBits != numPosBits)
			{
				m_NumPosBits = numPosBits;
				m_PosMask = (uint)((1 << numPosBits) - 1);
				m_NumPrevBits = numPrevBits;
				uint num = (uint)(1 << m_NumPrevBits + m_NumPosBits);
				m_Coders = new Decoder2[num];
				for (uint num2 = 0u; num2 < num; num2++)
				{
					m_Coders[num2].Create();
				}
			}
		}

		public void Init()
		{
			uint num = (uint)(1 << m_NumPrevBits + m_NumPosBits);
			for (uint num2 = 0u; num2 < num; num2++)
			{
				m_Coders[num2].Init();
			}
		}

		private uint GetState(uint pos, byte prevByte)
		{
			return ((pos & m_PosMask) << m_NumPrevBits) + (uint)(prevByte >> 8 - m_NumPrevBits);
		}

		public byte DecodeNormal(l rangeDecoder, uint pos, byte prevByte)
		{
			return m_Coders[GetState(pos, prevByte)].DecodeNormal(rangeDecoder);
		}

		public byte DecodeWithMatchByte(l rangeDecoder, uint pos, byte prevByte, byte matchByte)
		{
			return m_Coders[GetState(pos, prevByte)].DecodeWithMatchByte(rangeDecoder, matchByte);
		}
	}

	private v m_a = new v();

	private l m_b = new l();

	private n[] m_c = new n[192];

	private n[] m_d = new n[12];

	private n[] m_e = new n[12];

	private n[] f = new n[12];

	private n[] g = new n[12];

	private n[] h = new n[192];

	private BitTreeDecoder[] i = new BitTreeDecoder[4];

	private n[] j = new n[114];

	private BitTreeDecoder k = new BitTreeDecoder(4);

	private LenDecoder l = new LenDecoder();

	private LenDecoder m = new LenDecoder();

	private LiteralDecoder n = new LiteralDecoder();

	private uint o;

	private uint p;

	private uint m_q;

	private bool r;

	public q()
	{
		o = uint.MaxValue;
		for (int num = 0; (long)num < 4L; num++)
		{
			i[num] = new BitTreeDecoder(6);
		}
	}

	private void a(uint dictionarySize)
	{
		if (o != dictionarySize)
		{
			o = dictionarySize;
			p = Math.Max(o, 1u);
			uint windowSize = Math.Max(p, 4096u);
			this.m_a.a(windowSize);
		}
	}

	private void b(int lp, int lc)
	{
		if (lp > 8)
		{
			throw new d();
		}
		if (lc > 8)
		{
			throw new d();
		}
		n.Create(lp, lc);
	}

	private void c(int pb)
	{
		if (pb > 4)
		{
			throw new d();
		}
		uint num = (uint)(1 << pb);
		l.Create(num);
		m.Create(num);
		m_q = num - 1;
	}

	private void d(Stream inStream, Stream outStream)
	{
		this.m_b.a(inStream);
		this.m_a.b(outStream, r);
		for (uint num = 0u; num < 12; num++)
		{
			for (uint num2 = 0u; num2 <= m_q; num2++)
			{
				uint num3 = (num << 4) + num2;
				this.m_c[num3].b();
				h[num3].b();
			}
			this.m_d[num].b();
			this.m_e[num].b();
			f[num].b();
			g[num].b();
		}
		n.Init();
		for (uint num = 0u; num < 4; num++)
		{
			i[num].Init();
		}
		for (uint num = 0u; num < 114; num++)
		{
			j[num].b();
		}
		l.Init();
		m.Init();
		k.Init();
	}

	public void Code(Stream inStream, Stream outStream, long inSize, long outSize, e progress)
	{
		d(inStream, outStream);
		p.a a2 = default;
		a2.a();
		uint num = 0u;
		uint num2 = 0u;
		uint num3 = 0u;
		uint num4 = 0u;
		ulong num5 = 0uL;
		if (num5 < (ulong)outSize)
		{
			if (this.m_c[a2.a << 4].c(this.m_b) != 0)
			{
				throw new c();
			}
			a2.b();
			byte b2 = n.DecodeNormal(this.m_b, 0u, 0);
			this.m_a.g(b2);
			num5++;
		}
		while (num5 < (ulong)outSize)
		{
			uint num6 = (uint)(int)num5 & m_q;
			if (this.m_c[(a2.a << 4) + num6].c(this.m_b) == 0)
			{
				byte prevByte = this.m_a.h(0u);
				byte b3 = (a2.f() ? n.DecodeNormal(this.m_b, (uint)num5, prevByte) : n.DecodeWithMatchByte(this.m_b, (uint)num5, prevByte, this.m_a.h(num)));
				this.m_a.g(b3);
				a2.b();
				num5++;
				continue;
			}
			uint num8;
			if (this.m_d[a2.a].c(this.m_b) == 1)
			{
				if (this.m_e[a2.a].c(this.m_b) == 0)
				{
					if (h[(a2.a << 4) + num6].c(this.m_b) == 0)
					{
						a2.e();
						this.m_a.g(this.m_a.h(num));
						num5++;
						continue;
					}
				}
				else
				{
					uint num7;
					if (f[a2.a].c(this.m_b) == 0)
					{
						num7 = num2;
					}
					else
					{
						if (g[a2.a].c(this.m_b) == 0)
						{
							num7 = num3;
						}
						else
						{
							num7 = num4;
							num4 = num3;
						}
						num3 = num2;
					}
					num2 = num;
					num = num7;
				}
				num8 = m.Decode(this.m_b, num6) + 2;
				a2.d();
			}
			else
			{
				num4 = num3;
				num3 = num2;
				num2 = num;
				num8 = 2 + l.Decode(this.m_b, num6);
				a2.c();
				uint num9 = i[global::p.a(num8)].Decode(this.m_b);
				if (num9 >= 4)
				{
					int num10 = (int)((num9 >> 1) - 1);
					num = (2 | (num9 & 1)) << num10;
					if (num9 < 14)
					{
						num += BitTreeDecoder.ReverseDecode(j, num - num9 - 1, this.m_b, num10);
					}
					else
					{
						num += this.m_b.h(num10 - 4) << 4;
						num += k.ReverseDecode(this.m_b);
					}
				}
				else
				{
					num = num9;
				}
			}
			if (num >= this.m_a.f + num5 || num >= p)
			{
				if (num == uint.MaxValue)
				{
					break;
				}
				throw new c();
			}
			this.m_a.f(num, num8);
			num5 += num8;
		}
		this.m_a.e();
		this.m_a.d();
		this.m_b.b();
	}

	public void SetDecoderProperties(byte[] properties)
	{
		if (properties.Length < 5)
		{
			throw new d();
		}
		int lc = properties[0] % 9;
		int num = properties[0] / 9;
		int lp = num % 5;
		int num2 = num / 5;
		if (num2 > 4)
		{
			throw new d();
		}
		uint num3 = 0u;
		for (int num4 = 0; num4 < 4; num4++)
		{
			num3 += (uint)(properties[1 + num4] << num4 * 8);
		}
		a(num3);
		b(lp, lc);
		c(num2);
	}

	public bool e(Stream stream)
	{
		r = true;
		return this.m_a.c(stream);
	}
}
