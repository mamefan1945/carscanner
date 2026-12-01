using System;
using System.IO;

internal sealed class al
{
	public sealed class a
	{
		private c m_a = new c(32769);

		private b l;

		private ak m;

		private int b = -1;

		private int c = -1;

		private bool n;

		private int o;

		private long p;

		private long q;

		private bool r;

		private int s;

		private bool t;

		public a(Stream _E000)
		{
			l = new b(_E000);
		}

		public int ad(byte[] _E000, int _E001, int _E002)
		{
			if (_E002 == 0 || false || r)
			{
				return 0;
			}
			int num = 0;
			if (num != 0)
			{
				goto IL_0025;
			}
			goto IL_009c;
			IL_0034:
			if (b < 0 && !r)
			{
				goto IL_0025;
			}
			if (!r || 1 == 0)
			{
				int num2 = af(_E000, _E001 + num, _E002 - num);
				while (true)
				{
					int num3 = 0;
					while (true)
					{
						switch (num3)
						{
						case 0:
							goto IL_0083;
						case 1:
							num += num2;
							num3 = 2;
							continue;
						case 2:
							goto end_IL_007f;
						}
						break;
						IL_0083:
						if (num2 > 0)
						{
							num3 = 1;
							continue;
						}
						b = -1;
						goto end_IL_007f;
					}
					continue;
					end_IL_007f:
					break;
				}
				goto IL_009c;
			}
			goto IL_00a0;
			IL_009c:
			if (num < _E002)
			{
				goto IL_0034;
			}
			goto IL_00a0;
			IL_00a0:
			return num;
			IL_0025:
			r = !ae();
			goto IL_0034;
		}

		private bool ae()
		{
			if (((!n) ? (~-9 >> 3) : (~-554129386 + -554129385)) == 0)
			{
				return (byte)(-0 >> 7) != 0;
			}
			p = l.c;
			int num2 = default;
			while (true)
			{
				int num = ~-108613473 - 108613466;
				while (true)
				{
					switch (num)
					{
					case 0:
						t = (byte)(-(~0)) != 0;
						num = -635072737 ^ -635072745;
						continue;
					case 1:
						if (b == -(0x298828 ^ -2721840))
						{
							num = 0x1330C4AE ^ 0x1330C4AC;
							continue;
						}
						if (b == -(702647389 + -702647403))
						{
							ai[] array = global::ag.d;
							while (true)
							{
								int num3 = 397891166 + -397891166;
								while (true)
								{
									switch (num3)
									{
									case 0:
									{
										ai[] array2 = global::ag.e;
										num3 = -45465504 + 45465552 >> 4;
										continue;
									}
									case 1:
										m = global::ag.f;
										num3 = -410747266 ^ -410747268;
										continue;
									case 2:
										t = false;
										num3 = 0x2598133E ^ 0x2598133A;
										continue;
									case 3:
										o = -531085750 - -531085750;
										num3 = -199033677 ^ -199033678;
										continue;
									case 4:
										goto end_IL_01e6;
									}
									break;
								}
								continue;
								end_IL_01e6:
								break;
							}
						}
						else if (b == (-1383193616 >> 1) + 691596810)
						{
							am(l, out var array, out var array2);
							while (true)
							{
								int num4 = ~(0x223BE310 ^ -574350097);
								while (true)
								{
									switch (num4)
									{
									case 0:
										o = 0 << 7 >> 6;
										num4 = -265425547 - -265425548;
										continue;
									case 1:
										m = global::ag.k(array, array2);
										num4 = ~-3;
										continue;
									case 2:
										goto end_IL_02b5;
									}
									break;
								}
								continue;
								end_IL_02b5:
								break;
							}
							t = (byte)(-(-475612340 + 475612340)) != 0;
						}
						goto case 8;
					case 2:
						l.ap();
						num = 2 << 4 >> 3;
						continue;
					case 3:
						b = l.ao((1471331824 >> 3) - 183916474);
						num = (-792957256 ^ 0xBC9B008) - -613032273;
						continue;
					case 4:
						num2 = l.ao(-309270238 - -309270254) ^ 0x7007;
						num = (0x16D3C827 ^ 0x16D3CAA7) >> 7;
						continue;
					case 5:
						o = num2;
						num = -694869019 ^ -694869022;
						continue;
					case 6:
						n = l.ao(-313455785 - -313455786) > -(0 >> 3);
						num = -(598348247 + -598348250);
						continue;
					case 7:
						m = null;
						num = ~(-4 >> 2);
						continue;
					case 8:
						q = l.c;
						return (byte)(-(204813169 - 204813170)) != 0;
					}
					break;
				}
			}
		}

		private int af(byte[] _E000, int _E001, int _E002)
		{
			int num = _E001;
			if (b == 4 << 6 >> 5)
			{
				if (o > -(~-1))
				{
					int num2 = Math.Min(_E002, o);
					while (true)
					{
						int num3 = -603992931 ^ -603992930;
						while (true)
						{
							switch (num3)
							{
							case 0:
								m_a.@as(_E000, _E001, num2);
								num3 = -5699898 + 5700026 >> 5;
								continue;
							case 1:
								_E001 += num2;
								num3 = 111764361 - 111764356;
								continue;
							case 2:
								_E002 -= num2;
								num3 = ~-2;
								continue;
							case 3:
								l.aq(_E000, _E001, num2);
								num3 = ~-1 << 5;
								continue;
							case 4:
								o -= num2;
								num3 = 467692045 + -467692043;
								continue;
							case 5:
								goto end_IL_004e;
							}
							break;
						}
						continue;
						end_IL_004e:
						break;
					}
				}
			}
			else if (((!t) ? (-(0 << 7)) : (-(-32 >> 5))) == 0)
			{
				if (s > -471001881 - -471001881 >> 6)
				{
					ag(_E000, ref _E001, ref _E002);
				}
				if (_E002 > 0 >> 3 << 4)
				{
					int num9 = default;
					do
					{
						int num4 = aj(l, m.a);
						t = num4 == -679544730 + 679544762 << 3;
						if (((!t) ? (~(271772734 + -271772735)) : (-(0x186CFC89 ^ -409795722))) != 0)
						{
							break;
						}
						if (num4 < -113532607 + 113533631 >> 2)
						{
							int num5 = _E001;
							_E001 = num5 + (0x25E75015 ^ 0x25E75014);
							_E000[num5] = (byte)num4;
							while (true)
							{
								int num6 = -0 >> 6;
								while (true)
								{
									switch (num6)
									{
									case 0:
										m_a.ar((byte)num4);
										num6 = -(-574952079) ^ 0x2245128E;
										continue;
									case 1:
										_E002--;
										num6 = ~-16974214 + -16974211;
										continue;
									case 2:
										goto end_IL_01b8;
									}
									break;
								}
								continue;
								end_IL_01b8:
								break;
							}
						}
						else
						{
							if (num4 > 731591567 - 499794234 + -231797048)
							{
								continue;
							}
							int num7 = ak(l, num4);
							while (true)
							{
								int num8 = ~(-100948018 - -100948015);
								while (true)
								{
									switch (num8)
									{
									case 0:
										c = num9;
										num8 = ~-253273378 + -253273376;
										continue;
									case 1:
										s = num7;
										num8 = (19896075 << 1) - 39792147;
										continue;
									case 2:
										num9 = al(l, m.l);
										num8 = 0 << 7 >> 3;
										continue;
									case 3:
										goto end_IL_0241;
									}
									break;
								}
								continue;
								end_IL_0241:
								break;
							}
							ag(_E000, ref _E001, ref _E002);
						}
					}
					while (_E002 > -(-561374786 ^ -561374786));
				}
			}
			q = l.c;
			return _E001 - num;
		}

		private void ag(byte[] _E000, ref int _E001, ref int _E002)
		{
			int num = Math.Min(s, _E002);
			byte[] array = default;
			while (true)
			{
				int num2 = 0;
				while (true)
				{
					switch (num2)
					{
					case 0:
						array = m_a.at(c, Math.Min(num, c));
						num2 = 1;
						continue;
					case 1:
						_E002 -= num;
						num2 = 2;
						continue;
					case 2:
						s -= num;
						num2 = 3;
						continue;
					case 3:
						while (num > array.Length)
						{
							Array.Copy(array, 0, _E000, _E001, array.Length);
							while (true)
							{
								int num3 = 0;
								while (true)
								{
									switch (num3)
									{
									case 0:
										_E001 += array.Length;
										num3 = 1;
										continue;
									case 1:
										num -= array.Length;
										num3 = 2;
										continue;
									case 2:
										goto end_IL_008c;
									}
									break;
								}
								continue;
								end_IL_008c:
								break;
							}
							m_a.@as(array, 0, array.Length);
						}
						Array.Copy(array, 0, _E000, _E001, num);
						while (true)
						{
							int num4 = 1;
							while (true)
							{
								switch (num4)
								{
								case 0:
									m_a.@as(array, 0, num);
									num4 = 2;
									continue;
								case 1:
									_E001 += num;
									num4 = 0;
									continue;
								case 2:
									return;
								}
								break;
							}
						}
					}
					break;
				}
			}
		}

		public bool ah(int _E000)
		{
			byte[] array = new byte[1024];
			int num;
			while (_E000 > 0 && (num = ad(array, 0, Math.Min(1024, _E000))) > 0)
			{
				_E000 -= num;
			}
			return _E000 <= 0;
		}

		public void ai()
		{
			byte[] array = new byte[1024];
			while (ad(array, 0, 1024) > 0)
			{
			}
		}

		private static int aj(b _E000, aj _E001)
		{
			while (_E001 != null && 0 == 0 && !_E001.a)
			{
				_E001 = ((_E000.ao(1) > 0) ? _E001.b : _E001.m);
			}
			return _E001.l;
		}

		private static int ak(b _E000, int _E001)
		{
			global::ag.n(_E001, out var _E0012, out var _E002);
			if (_E002 > 0)
			{
				return _E0012 + _E000.ao(_E002);
			}
			return _E0012;
		}

		private static int al(b _E000, aj _E001)
		{
			int num = aj(_E000, _E001);
			int num4 = default;
			int num5 = default;
			int num3 = default;
			while (true)
			{
				int num2 = 2;
				while (true)
				{
					switch (num2)
					{
					case 0:
						num4 = _E000.ao(num5);
						num2 = 4;
						continue;
					case 1:
						if (num5 > 0)
						{
							num2 = 0;
							continue;
						}
						return num3;
					case 2:
						num3 = global::ag.j[num];
						num2 = 3;
						continue;
					case 3:
						num5 = global::ag.k[num];
						num2 = 1;
						continue;
					case 4:
						return num3 + num4;
					}
					break;
				}
			}
		}

		private void am(b _E000, out ai[] _E001, out ai[] _E002)
		{
			int num = _E000.ao(5) + 257;
			int num4 = default;
			int num3 = default;
			int[] array = default;
			int[] array3 = default;
			int num7 = default;
			int num6 = default;
			int[] array2 = default;
			int num9 = default;
			while (true)
			{
				int num2 = 5;
				while (true)
				{
					switch (num2)
					{
					case 0:
						num4 = _E000.ao(4) + 4;
						num2 = 4;
						continue;
					case 1:
						num3 = 0;
						num2 = 6;
						continue;
					case 2:
						array = new int[19];
						num2 = 1;
						continue;
					case 3:
						array[array3[num3]] = _E000.ao(3);
						num2 = 7;
						continue;
					case 4:
						array3 = global::ag.g;
						num2 = 2;
						continue;
					case 5:
						num7 = _E000.ao(5) + 1;
						num2 = 0;
						continue;
					case 6:
						if (num3 != 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_00a4;
					case 7:
						{
							num3++;
							goto IL_00a4;
						}
						IL_00a4:
						if (num3 >= num4)
						{
							aj aj2 = global::ag.l(global::ag.i(array));
							while (true)
							{
								int num5 = 2;
								while (true)
								{
									switch (num5)
									{
									case 0:
										_E001 = new ai[num];
										num5 = 3;
										continue;
									case 1:
										if (num6 != 0)
										{
											num5 = 4;
											continue;
										}
										goto IL_012b;
									case 2:
										array2 = an(_E000, aj2, num + num7);
										num5 = 0;
										continue;
									case 3:
										num6 = 0;
										num5 = 1;
										continue;
									case 4:
										_E001[num6].l = array2[num6];
										num5 = 5;
										continue;
									case 5:
										{
											num6++;
											goto IL_012b;
										}
										IL_012b:
										if (num6 >= num)
										{
											global::ag.j(_E001);
											while (true)
											{
												int num8 = 3;
												while (true)
												{
													switch (num8)
													{
													case 0:
														num9 = 0;
														num8 = 1;
														continue;
													case 1:
														if (num9 != 0)
														{
															num8 = 2;
															continue;
														}
														goto IL_0197;
													case 2:
														_E002[num9].l = array2[num9 + num];
														num8 = 4;
														continue;
													case 3:
														_E002 = new ai[num7];
														num8 = 0;
														continue;
													case 4:
														{
															num9++;
															goto IL_0197;
														}
														IL_0197:
														if (num9 >= num7)
														{
															global::ag.j(_E002);
															return;
														}
														goto case 2;
													}
													break;
												}
											}
										}
										goto case 4;
									}
									break;
								}
							}
						}
						goto case 3;
					}
					break;
				}
			}
		}

		private static int[] an(b _E000, aj _E001, int _E002)
		{
			int[] array = new int[_E002];
			int num2 = default;
			int num3 = default;
			int num6 = default;
			int num8 = default;
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						num2 = 0;
						num = 4;
						continue;
					case 1:
						if (num3 < 16)
						{
							num = 3;
							continue;
						}
						if (num3 == 16)
						{
							int num4 = _E000.ao(2) + 3;
							while (true)
							{
								int num5 = 1;
								while (true)
								{
									switch (num5)
									{
									case 0:
										if (num6 != 0)
										{
											num5 = 2;
											continue;
										}
										goto IL_00b9;
									case 1:
										num6 = 0;
										num5 = 0;
										continue;
									case 2:
										array[num2 + num6] = array[num2 - 1];
										num5 = 3;
										continue;
									case 3:
										{
											num6++;
											goto IL_00b9;
										}
										IL_00b9:
										if (num6 >= num4)
										{
											goto end_IL_008d;
										}
										goto case 2;
									}
									break;
								}
								continue;
								end_IL_008d:
								break;
							}
							num2 += num4 - 1;
						}
						else if (num3 == 17)
						{
							while (true)
							{
								int num7 = 1;
								while (true)
								{
									switch (num7)
									{
									case 0:
										num2 += num8 - 1;
										num7 = 2;
										continue;
									case 1:
										num8 = _E000.ao(3) + 3;
										num7 = 0;
										continue;
									case 2:
										goto end_IL_00e0;
									}
									break;
								}
								continue;
								end_IL_00e0:
								break;
							}
						}
						else if (num3 == 18)
						{
							int num9 = _E000.ao(7) + 11;
							num2 += num9 - 1;
						}
						goto case 5;
					case 2:
						num3 = aj(_E000, _E001);
						num = 1;
						continue;
					case 3:
						array[num2] = num3;
						num = 5;
						continue;
					case 4:
						if (num2 != 0)
						{
							num = 2;
							continue;
						}
						goto IL_011f;
					case 5:
						{
							num2++;
							goto IL_011f;
						}
						IL_011f:
						if (num2 >= _E002)
						{
							return array;
						}
						goto case 2;
					}
					break;
				}
			}
		}
	}

	private sealed class b
	{
		private uint a;

		private int l;

		private int m;

		private Stream m_b;

		internal long c;

		internal b(Stream _E000)
		{
			m_b = _E000;
		}

		internal int ao(int _E000)
		{
			c += _E000;
			for (int num = _E000 - (m - l); num > 0; num -= 8)
			{
				a |= checked((uint)m_b.ReadByte()) << m;
				m += 8;
			}
			int result = (int)(a >> l) & ((1 << _E000) - 1);
			l += _E000;
			if (m == l)
			{
				m = (l = 0);
				a = 0u;
				return result;
			}
			if (l >= 8)
			{
				a >>= l;
				m -= l;
				l = 0;
			}
			return result;
		}

		internal void ap()
		{
			if (m != l)
			{
				c += m - l;
			}
			m = (l = 0);
			a = 0u;
		}

		internal void aq(byte[] _E000, int _E001, int _E002)
		{
			int num = m_b.Read(_E000, _E001, _E002);
			c += num << 3;
		}
	}

	private sealed class c
	{
		private byte[] a;

		private int l;

		internal int m;

		internal long b;

		internal c(int _E000)
		{
			m = _E000;
			a = new byte[_E000];
		}

		internal void ar(byte _E000)
		{
			a[l++] = _E000;
			if (l >= m)
			{
				l = 0;
			}
			b++;
		}

		internal void @as(byte[] _E000, int _E001, int _E002)
		{
			b += _E002;
			int length = default;
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (_E002 >= m)
						{
							num = 2;
							continue;
						}
						if (l + _E002 > m)
						{
							int num2 = m - l;
							while (true)
							{
								int num3 = 2;
								while (true)
								{
									switch (num3)
									{
									case 0:
										Array.Copy(_E000, _E001 + num2, a, 0, length);
										num3 = 1;
										continue;
									case 1:
										l = length;
										num3 = 4;
										continue;
									case 2:
										length = l + _E002 - m;
										num3 = 3;
										continue;
									case 3:
										Array.Copy(_E000, _E001, a, l, num2);
										num3 = 0;
										continue;
									case 4:
										return;
									}
									break;
								}
							}
						}
						Array.Copy(_E000, _E001, a, l, _E002);
						while (true)
						{
							int num4 = 1;
							while (true)
							{
								switch (num4)
								{
								case 0:
									if (l == m)
									{
										num4 = 2;
										continue;
									}
									return;
								case 1:
									l += _E002;
									num4 = 0;
									continue;
								case 2:
									l = 0;
									return;
								}
								break;
							}
						}
					case 1:
						l = 0;
						num = 3;
						continue;
					case 2:
						Array.Copy(_E000, _E001, a, 0, m);
						num = 1;
						continue;
					case 3:
						return;
					}
					break;
				}
			}
		}

		internal byte[] at(int _E000, int _E001)
		{
			byte[] array = new byte[_E001];
			while (true)
			{
				int num = 1;
				while (true)
				{
					switch (num)
					{
					case 0:
						Array.Copy(a, l - _E000, array, 0, _E001);
						num = 2;
						continue;
					case 1:
					{
						if (l >= _E000)
						{
							num = 0;
							continue;
						}
						int num2 = _E000 - l;
						while (true)
						{
							int num3 = 0;
							while (true)
							{
								switch (num3)
								{
								case 0:
									goto IL_0071;
								case 1:
									Array.Copy(a, 0, array, num2, _E001 - num2);
									num3 = 3;
									continue;
								case 2:
									Array.Copy(a, m - num2, array, 0, num2);
									num3 = 1;
									continue;
								case 3:
									goto end_IL_006d;
								}
								break;
								IL_0071:
								if (num2 < _E001)
								{
									num3 = 2;
									continue;
								}
								Array.Copy(a, m - num2, array, 0, _E001);
								goto end_IL_006d;
							}
							continue;
							end_IL_006d:
							break;
						}
						goto case 2;
					}
					case 2:
						return array;
					}
					break;
				}
			}
		}
	}

	public static void aa(Stream _E000, Stream _E001)
	{
		byte[] array = new byte[81920];
		a a2 = new a(_E000);
		while (true)
		{
			int num = a2.ad(array, 0, array.Length);
			while (true)
			{
				IL_0032:
				int num2 = 1;
				while (true)
				{
					switch (num2)
					{
					case 2:
						break;
					default:
						goto IL_0032;
					case 0:
						_E001.Write(array, 0, num);
						num2 = 2;
						continue;
					case 1:
						if (num > 0)
						{
							num2 = 0;
							continue;
						}
						return;
					}
					break;
				}
				break;
			}
		}
	}

	internal static int ab(int value)
	{
		return (value - ((-900322672 ^ -570696191) + -397276239)) switch
		{
			6 => -(-(-544331863 ^ -544331849) << 2), 
			0 => -1199828215 - -662938204 - -536889995, 
			2 => -408502491 - -408502467 >> 2, 
			8 => ~((-(-417877167) - 495360252) ^ 0x49E4C4E), 
			9 => -((-327105711 ^ 0xB601D31) + 404693396), 
			7 => -(~(-65)) >> 6, 
			_ => ~(-223831497 ^ -223831497), 
		};
	}

	internal static int ac(int value)
	{
		return (value - (~(95814820 - -555077892) - -650893017 >> 2)) switch
		{
			1 => -(0x147A64CA ^ -82589841) ^ 0x10965C5E, 
			8 => ~918813590 - -551028427 + 367785192, 
			2 => ~(-8775649 - 295652795 + 304429435) >> 5, 
			7 => 0x271CC7E5 ^ -656197629, 
			6 => ~(15904025 - 15904053 << 5 >> 7), 
			3 => -(-424963758 - 28940851 + 453904610 << 2), 
			0 => 15872 >> 3 >> 6, 
			9 => (982989774 >> 1) - 491493927 >> 5, 
			18 => (1413111104 >> 5) - 44159747, 
			11 => -547129878 - -5520707 + 541609162, 
			14 => ~(~132447480 << 2) + -529789936, 
			16 => -(~(-(-325887164) - 694265167)) - -368378011, 
			_ => -460710437 ^ 0x1B75E224, 
		};
	}
}
