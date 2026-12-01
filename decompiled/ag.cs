using System;

internal sealed class ag
{
	private sealed class c
	{
		internal static int[] u(int[] _E000, int _E001)
		{
			int[] array = new int[_E000.Length];
			int num2 = default;
			int[] array2 = default;
			int num4 = default;
			int num6 = default;
			while (true)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						if (num2 != 0)
						{
							num = 3;
							continue;
						}
						goto IL_005c;
					case 1:
						num2 = 0;
						num = 0;
						continue;
					case 2:
						array2 = new int[_E000.Length];
						num = 1;
						continue;
					case 3:
						array[num2] = num2;
						num = 4;
						continue;
					case 4:
						{
							num2++;
							goto IL_005c;
						}
						IL_005c:
						if (num2 >= array.Length)
						{
							Array.Copy(_E000, array2, _E000.Length);
							while (true)
							{
								int num3 = 1;
								while (true)
								{
									switch (num3)
									{
									case 0:
										num4 = 0;
										num3 = 2;
										continue;
									case 1:
										Array.Sort(array2, array);
										num3 = 0;
										continue;
									case 2:
										if (num4 != 0)
										{
											num3 = 3;
											continue;
										}
										goto IL_00aa;
									case 3:
										{
											num4++;
											goto IL_00aa;
										}
										IL_00aa:
										if (num4 >= array2.Length || array2[num4] != 0)
										{
											int[] array3 = new int[array2.Length - num4];
											Array.Copy(array2, num4, array3, 0, array3.Length);
											int[] array4;
											if (array3.Length == 0 || 1 == 0)
											{
												array4 = new int[0];
											}
											else
											{
												array4 = ((array3.Length != 1) ? v(array3, _E001) : new int[1] { 1 });
											}
											int[] array5 = new int[_E000.Length];
											while (true)
											{
												int num5 = 0;
												while (true)
												{
													switch (num5)
													{
													case 0:
														num6 = 0;
														num5 = 2;
														continue;
													case 1:
														array5[array[num6 + num4]] = array4[num6];
														num5 = 3;
														continue;
													case 2:
														if (num6 != 0)
														{
															num5 = 1;
															continue;
														}
														goto IL_0159;
													case 3:
														{
															num6++;
															goto IL_0159;
														}
														IL_0159:
														if (num6 >= array4.Length)
														{
															return array5;
														}
														goto case 1;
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
						goto case 3;
					}
					break;
				}
			}
		}

		private static int[] v(int[] _E000, int _E001)
		{
			int num = _E000.Length;
			int num3 = default;
			int[] array2 = default;
			int[][] array = default;
			int num5 = default;
			int num12 = default;
			int num8 = default;
			while (true)
			{
				int num2 = 3;
				while (true)
				{
					int[] array3;
					int num6;
					switch (num2)
					{
					case 0:
						if (num3 != 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_0083;
					case 1:
						array2[num3] = _E000[num3 * 2] + _E000[num3 * 2 + 1];
						num2 = 6;
						continue;
					case 2:
						array2 = new int[_E000.Length / 2];
						num2 = 5;
						continue;
					case 3:
						array = new int[_E001][];
						num2 = 4;
						continue;
					case 4:
						array[0] = _E000;
						num2 = 2;
						continue;
					case 5:
						num3 = 0;
						num2 = 0;
						continue;
					case 6:
						{
							num3++;
							goto IL_0083;
						}
						IL_0094:
						array3 = w(array2, _E000);
						while (true)
						{
							int num4 = 0;
							while (true)
							{
								switch (num4)
								{
								case 0:
									array[num6] = array3;
									num4 = 2;
									continue;
								case 1:
									num5 = 0;
									num4 = 4;
									continue;
								case 2:
									array2 = new int[array3.Length / 2];
									num4 = 1;
									continue;
								case 3:
									array2[num5] = array3[num5 * 2] + array3[num5 * 2 + 1];
									num4 = 5;
									continue;
								case 4:
									if (num5 != 0)
									{
										num4 = 3;
										continue;
									}
									goto IL_0110;
								case 5:
									{
										num5++;
										goto IL_0110;
									}
									IL_0110:
									if (num5 >= array2.Length)
									{
										goto end_IL_00be;
									}
									goto case 3;
								}
								break;
							}
							continue;
							end_IL_00be:
							break;
						}
						num6++;
						goto IL_011d;
						IL_0083:
						if (num3 < array2.Length)
						{
							goto case 1;
						}
						num6 = 1;
						if (num6 == 0)
						{
							goto IL_0094;
						}
						goto IL_011d;
						IL_011d:
						if (num6 >= _E001)
						{
							int[] array4 = new int[num];
							while (true)
							{
								int num7 = 0;
								while (true)
								{
									switch (num7)
									{
									case 0:
										num12 = num - 1;
										num7 = 1;
										continue;
									case 1:
										num8 = _E001 - 1;
										num7 = 2;
										continue;
									case 2:
										while (num8 >= 0)
										{
											int[] array5 = array[num8];
											int num9 = 0;
											int num10 = 0;
											int num11 = 0;
											if (num11 != 0)
											{
												goto IL_016f;
											}
											goto IL_01a2;
											IL_016f:
											if (num10 < _E000.Length && _E000[num10] == array5[num11])
											{
												array4[num10]++;
												num10++;
											}
											else
											{
												num9++;
											}
											num11++;
											goto IL_01a2;
											IL_01a2:
											if (num11 >= num12 * 2)
											{
												num12 = num9;
												num8--;
												continue;
											}
											goto IL_016f;
										}
										return array4;
									}
									break;
								}
							}
						}
						goto IL_0094;
					}
					break;
				}
			}
		}

		private static int[] w(int[] _E000, int[] _E001)
		{
			int[] array = new int[_E000.Length + _E001.Length];
			int num2 = default;
			int num4 = default;
			int num3 = default;
			while (true)
			{
				int num = 2;
				while (true)
				{
					switch (num)
					{
					case 0:
						num2 = 0;
						num = 4;
						continue;
					case 1:
						array[num2++] = _E000[num4++];
						num = 6;
						continue;
					case 2:
						num4 = 0;
						num = 3;
						continue;
					case 3:
						num3 = 0;
						num = 0;
						continue;
					case 4:
						if (num2 != 0)
						{
							num = 5;
							continue;
						}
						goto case 6;
					case 5:
						if (_E000[num4] < _E001[num3])
						{
							num = 1;
							continue;
						}
						array[num2++] = _E001[num3++];
						goto case 6;
					case 6:
						if (num4 >= _E000.Length || num3 >= _E001.Length)
						{
							while (num4 < _E000.Length)
							{
								array[num2++] = _E000[num4++];
							}
							while (num3 < _E001.Length)
							{
								array[num2++] = _E001[num3++];
							}
							return array;
						}
						goto case 5;
					}
					break;
				}
			}
		}
	}

	private struct d
	{
		internal ai a;

		internal ushort l;
	}

	internal static ai[] d;

	internal static ai[] e;

	internal static ak f;

	internal static readonly int[] g;

	internal static readonly int[] h;

	internal static readonly int[] i;

	internal static readonly int[] j;

	internal static readonly int[] k;

	static ag()
	{
		int num3 = default;
		int num2 = default;
		int num6 = default;
		int num5 = default;
		while (true)
		{
			int num = 16;
			while (true)
			{
				switch (num)
				{
				case 0:
					ag.g[6] = 9;
					ag.g[7] = 6;
					ag.g[8] = 10;
					num = 13;
					continue;
				case 1:
					ag.g[15] = 2;
					ag.g[16] = 14;
					ag.g[17] = 1;
					num = 3;
					continue;
				case 2:
					ag.d = new ai[288];
					e = new ai[32];
					num = 8;
					continue;
				case 3:
					ag.g[18] = 15;
					ag.h = new int[29];
					ag.h[0] = 3;
					num = 9;
					continue;
				case 4:
					ag.g[2] = 18;
					ag.g[4] = 8;
					ag.g[5] = 7;
					num = 0;
					continue;
				case 5:
					ag.g[12] = 12;
					ag.g[13] = 3;
					ag.g[14] = 13;
					num = 1;
					continue;
				case 6:
					ag.h[28] = 258;
					ag.i = new int[29];
					num3 = 8;
					num = 19;
					continue;
				case 7:
					ag.h[10] = 15;
					ag.h[11] = 17;
					ag.h[12] = 19;
					num = 10;
					continue;
				case 8:
					ag.g = new int[19];
					ag.g[0] = 16;
					ag.g[1] = 17;
					num = 4;
					continue;
				case 9:
					ag.h[1] = 4;
					ag.h[2] = 5;
					ag.h[3] = 6;
					num = 17;
					continue;
				case 10:
					ag.h[13] = 23;
					ag.h[14] = 27;
					ag.h[15] = 31;
					num = 14;
					continue;
				case 11:
					ag.h[7] = 10;
					ag.h[8] = 11;
					ag.h[9] = 13;
					num = 7;
					continue;
				case 12:
					ag.h[19] = 59;
					ag.h[20] = 67;
					ag.h[21] = 83;
					num = 18;
					continue;
				case 13:
					ag.g[9] = 5;
					ag.g[10] = 11;
					ag.g[11] = 4;
					num = 5;
					continue;
				case 14:
					ag.h[16] = 35;
					ag.h[17] = 43;
					ag.h[18] = 51;
					num = 12;
					continue;
				case 15:
					ag.h[25] = 163;
					ag.h[26] = 195;
					ag.h[27] = 227;
					num = 6;
					continue;
				case 16:
					num = 2;
					continue;
				case 17:
					ag.h[4] = 7;
					ag.h[5] = 8;
					ag.h[6] = 9;
					num = 11;
					continue;
				case 18:
					ag.h[22] = 99;
					ag.h[23] = 115;
					ag.h[24] = 131;
					num = 15;
					continue;
				case 19:
					num2 = 0;
					if (num2 != 0)
					{
						goto IL_031c;
					}
					goto IL_0342;
				case 20:
					{
						ag.i[num3] = num2;
						num3++;
						goto IL_0342;
					}
					IL_0342:
					if (num3 >= 28)
					{
						ag.j = new int[30];
						while (true)
						{
							int num4 = 9;
							while (true)
							{
								int num7;
								int num8;
								int num9;
								int num10;
								int num11;
								switch (num4)
								{
								case 0:
									ag.j[20] = 1025;
									ag.j[21] = 1537;
									num4 = 10;
									continue;
								case 1:
									ag.j[6] = 9;
									ag.j[7] = 13;
									num4 = 12;
									continue;
								case 2:
									ag.j[16] = 257;
									ag.j[17] = 385;
									num4 = 16;
									continue;
								case 3:
									ag.k = new int[30];
									num6 = 4;
									num4 = 11;
									continue;
								case 4:
									ag.j[14] = 129;
									ag.j[15] = 193;
									num4 = 2;
									continue;
								case 5:
									ag.j[4] = 5;
									ag.j[5] = 7;
									num4 = 1;
									continue;
								case 6:
									ag.j[28] = 16385;
									ag.j[29] = 24577;
									num4 = 3;
									continue;
								case 7:
									ag.j[12] = 65;
									ag.j[13] = 97;
									num4 = 4;
									continue;
								case 8:
									ag.j[24] = 4097;
									ag.j[25] = 6145;
									num4 = 13;
									continue;
								case 9:
									ag.j[0] = 1;
									ag.j[1] = 2;
									num4 = 15;
									continue;
								case 10:
									ag.j[22] = 2049;
									ag.j[23] = 3073;
									num4 = 8;
									continue;
								case 11:
									num5 = 0;
									if (num5 != 0)
									{
										num4 = 17;
										continue;
									}
									goto IL_05b7;
								case 12:
									ag.j[8] = 17;
									ag.j[9] = 25;
									num4 = 14;
									continue;
								case 13:
									ag.j[26] = 8193;
									ag.j[27] = 12289;
									num4 = 6;
									continue;
								case 14:
									ag.j[10] = 33;
									ag.j[11] = 49;
									num4 = 7;
									continue;
								case 15:
									ag.j[2] = 3;
									ag.j[3] = 4;
									num4 = 5;
									continue;
								case 16:
									ag.j[18] = 513;
									ag.j[19] = 769;
									num4 = 0;
									continue;
								case 17:
									{
										if (num6 % 2 == 0 || 1 == 0)
										{
											num5++;
										}
										ag.k[num6] = num5;
										num6++;
										goto IL_05b7;
									}
									IL_05b7:
									if (num6 < 30)
									{
										goto case 17;
									}
									num7 = 0;
									if (num7 != 0)
									{
										goto IL_05c3;
									}
									goto IL_05f1;
									IL_05f1:
									if (num7 <= 143)
									{
										goto IL_05c3;
									}
									num8 = 144;
									if (num8 == 0)
									{
										goto IL_0605;
									}
									goto IL_063d;
									IL_063d:
									if (num8 <= 255)
									{
										goto IL_0605;
									}
									num9 = 256;
									if (num9 == 0)
									{
										goto IL_0651;
									}
									goto IL_0682;
									IL_0682:
									if (num9 <= 279)
									{
										goto IL_0651;
									}
									num10 = 280;
									if (num10 == 0)
									{
										goto IL_0696;
									}
									goto IL_06cd;
									IL_06cd:
									if (num10 <= 287)
									{
										goto IL_0696;
									}
									num11 = 0;
									if (num11 != 0)
									{
										goto IL_06dd;
									}
									goto IL_0708;
									IL_0708:
									if (num11 > 31)
									{
										f = k(ag.d, e);
										return;
									}
									goto IL_06dd;
									IL_06dd:
									e[num11].a = num11;
									e[num11].l = 5;
									num11++;
									goto IL_0708;
									IL_0696:
									ag.d[num10].a = 192 + num10 - 280;
									ag.d[num10].l = 8;
									num10++;
									goto IL_06cd;
									IL_0651:
									ag.d[num9].a = num9 - 256;
									ag.d[num9].l = 7;
									num9++;
									goto IL_0682;
									IL_0605:
									ag.d[num8].a = 400 + num8 - 144;
									ag.d[num8].l = 9;
									num8++;
									goto IL_063d;
									IL_05c3:
									ag.d[num7].a = 48 + num7;
									ag.d[num7].l = 8;
									num7++;
									goto IL_05f1;
								}
								break;
							}
						}
					}
					goto IL_031c;
					IL_031c:
					if (num3 % 4 != 0)
					{
						num = 20;
						continue;
					}
					if (0 == 0)
					{
						num2++;
					}
					goto case 20;
				}
				break;
			}
		}
	}

	internal static int g(int[] _E000, int[] _E001)
	{
		int num = 0;
		int num3 = default;
		while (true)
		{
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 0:
					num += _E000[num3] * _E001[num3];
					num2 = 3;
					continue;
				case 1:
					num3 = 0;
					num2 = 2;
					continue;
				case 2:
					if (num3 != 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_003e;
				case 3:
					{
						num3++;
						goto IL_003e;
					}
					IL_003e:
					if (num3 >= _E000.Length)
					{
						return num;
					}
					goto case 0;
				}
				break;
			}
		}
	}

	internal static int h(int[] _E000, int[] _E001)
	{
		int num = 0;
		int num3 = default;
		int num5 = default;
		while (true)
		{
			int num2 = 2;
			while (true)
			{
				switch (num2)
				{
				case 0:
					num += _E000[num3] * ag.d[num3].l;
					num2 = 3;
					continue;
				case 1:
					if (num3 != 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_004b;
				case 2:
					num3 = 0;
					num2 = 1;
					continue;
				case 3:
					{
						num3++;
						goto IL_004b;
					}
					IL_004b:
					if (num3 >= _E000.Length)
					{
						while (true)
						{
							int num4 = 2;
							while (true)
							{
								switch (num4)
								{
								case 0:
									num += _E001[num5] * e[num5].l;
									num4 = 3;
									continue;
								case 1:
									if (num5 != 0)
									{
										num4 = 0;
										continue;
									}
									goto IL_009e;
								case 2:
									num5 = 0;
									num4 = 1;
									continue;
								case 3:
									{
										num5++;
										goto IL_009e;
									}
									IL_009e:
									if (num5 >= _E001.Length)
									{
										return num;
									}
									goto case 0;
								}
								break;
							}
						}
					}
					goto case 0;
				}
				break;
			}
		}
	}

	internal static ai[] i(int[] _E000)
	{
		ai[] array = new ai[_E000.Length];
		int num2 = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num2 != 0)
					{
						num = 2;
						continue;
					}
					goto IL_004a;
				case 1:
					num2 = 0;
					num = 0;
					continue;
				case 2:
					array[num2].l = _E000[num2];
					num = 3;
					continue;
				case 3:
					{
						num2++;
						goto IL_004a;
					}
					IL_004a:
					if (num2 >= _E000.Length)
					{
						j(array);
						return array;
					}
					goto case 2;
				}
				break;
			}
		}
	}

	internal static void j(ai[] _E000)
	{
		int num = _E000[0].l;
		int num3 = default;
		int num5 = default;
		int num7 = default;
		int num8 = default;
		while (true)
		{
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 0:
					if (num3 == 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_0066;
				case 1:
					num3 = 1;
					num2 = 0;
					continue;
				case 2:
					if (num < _E000[num3].l)
					{
						num2 = 3;
						continue;
					}
					goto IL_0060;
				case 3:
					{
						num = _E000[num3].l;
						goto IL_0060;
					}
					IL_0060:
					num3++;
					goto IL_0066;
					IL_0066:
					if (num3 >= _E000.Length)
					{
						int[] array = new int[num + 1];
						while (true)
						{
							int num4 = 1;
							while (true)
							{
								switch (num4)
								{
								case 0:
									array[_E000[num5].l]++;
									num4 = 3;
									continue;
								case 1:
									num5 = 0;
									num4 = 2;
									continue;
								case 2:
									if (num5 != 0)
									{
										num4 = 0;
										continue;
									}
									goto IL_00c8;
								case 3:
									{
										num5++;
										goto IL_00c8;
									}
									IL_00c8:
									if (num5 >= _E000.Length)
									{
										int[] array2 = new int[num + 1];
										while (true)
										{
											int num6 = 3;
											while (true)
											{
												int num9;
												int num10;
												switch (num6)
												{
												case 0:
													array2[num7] = num8;
													num6 = 6;
													continue;
												case 1:
													num7 = 1;
													num6 = 2;
													continue;
												case 2:
													if (num7 == 0)
													{
														num6 = 5;
														continue;
													}
													goto IL_0143;
												case 3:
													num8 = 0;
													num6 = 4;
													continue;
												case 4:
													array[0] = 0;
													num6 = 1;
													continue;
												case 5:
													num8 = num8 + array[num7 - 1] << 1;
													num6 = 0;
													continue;
												case 6:
													{
														num7++;
														goto IL_0143;
													}
													IL_0143:
													if (num7 <= num)
													{
														goto case 5;
													}
													num9 = 0;
													if (num9 != 0)
													{
														goto IL_014f;
													}
													goto IL_018e;
													IL_018e:
													if (num9 >= _E000.Length)
													{
														return;
													}
													goto IL_014f;
													IL_014f:
													num10 = _E000[num9].l;
													if (num10 != 0 && 0 == 0)
													{
														_E000[num9].a = array2[num10];
														array2[num10]++;
													}
													num9++;
													goto IL_018e;
												}
												break;
											}
										}
									}
									goto case 0;
								}
								break;
							}
						}
					}
					goto case 2;
				}
				break;
			}
		}
	}

	internal static ak k(ai[] _E000, ai[] _E001)
	{
		return new ak
		{
			a = l(_E000),
			l = l(_E001)
		};
	}

	internal static aj l(ai[] _E000)
	{
		d[] array = new d[_E000.Length];
		int num4 = default;
		int num3 = default;
		d d2 = default;
		while (true)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				case 0:
					num4 = 0;
					num = 3;
					continue;
				case 1:
					if (num3 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_00b5;
				case 2:
					d2 = default;
					num = 5;
					continue;
				case 3:
					num3 = 0;
					num = 1;
					continue;
				case 4:
					if (_E000[num3].l > 0)
					{
						num = 2;
						continue;
					}
					goto IL_00b1;
				case 5:
					{
						while (true)
						{
							int num2 = 1;
							while (true)
							{
								switch (num2)
								{
								case 0:
									d2.l = (ushort)num3;
									num2 = 2;
									continue;
								case 1:
									d2.a = _E000[num3];
									num2 = 0;
									continue;
								case 2:
									goto end_IL_007f;
								}
								break;
							}
							continue;
							end_IL_007f:
							break;
						}
						array[num4++] = d2;
						goto IL_00b1;
					}
					IL_00b5:
					if (num3 >= _E000.Length)
					{
						return m(array, num4, 0, 0);
					}
					goto case 4;
					IL_00b1:
					num3++;
					goto IL_00b5;
				}
				break;
			}
		}
	}

	private static aj m(d[] _E000, int _E001, int _E002, int _E003)
	{
		d[] array = new d[_E001];
		int num4 = default;
		aj aj2 = default;
		d[] array2 = default;
		d d2 = default;
		int num2 = default;
		int num3 = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					if (num4 != 0)
					{
						num = 10;
						continue;
					}
					goto IL_0146;
				case 1:
					aj2 = new aj();
					num = 3;
					continue;
				case 2:
					array2 = new d[_E001];
					num = 1;
					continue;
				case 3:
					aj2.a = false;
					num = 7;
					continue;
				case 4:
					num4 = 0;
					num = 0;
					continue;
				case 5:
					if (d2.a.a == _E002)
					{
						num = 9;
						continue;
					}
					goto IL_00f3;
				case 6:
					if (d2.a.l == _E003)
					{
						num = 5;
						continue;
					}
					goto IL_00f3;
				case 7:
					num2 = (num3 = 0);
					num = 4;
					continue;
				case 8:
					aj2.l = d2.l;
					num = 11;
					continue;
				case 9:
					aj2.a = true;
					num = 8;
					continue;
				case 10:
					d2 = _E000[num4];
					num = 6;
					continue;
				case 11:
					{
						num4++;
						goto IL_0146;
					}
					IL_00f3:
					if (((d2.a.a >> d2.a.l - _E003 - 1) & 1) != 0 && 0 == 0)
					{
						array2[num2++] = d2;
					}
					else
					{
						array[num3++] = d2;
					}
					goto case 11;
					IL_0146:
					if (num4 >= _E001)
					{
						if (!aj2.a || 1 == 0)
						{
							if (num3 > 0)
							{
								aj2.m = m(array, num3, _E002 << 1, _E003 + 1);
							}
							if (num2 > 0)
							{
								aj2.b = m(array2, num2, (_E002 << 1) | 1, _E003 + 1);
							}
						}
						return aj2;
					}
					goto case 10;
				}
				break;
			}
		}
	}

	internal static void n(int _E000, out int _E001, out int _E002)
	{
		_E001 = ag.h[_E000 - 257];
		_E002 = ag.i[_E000 - 257];
	}

	internal static void o(int _E000, out int _E001, out int _E002, out int _E003)
	{
		int num = Array.BinarySearch(ag.h, _E000);
		if (num < 0)
		{
			num = ~num - 1;
		}
		_E001 = num + 257;
		while (true)
		{
			int num2 = 1;
			while (true)
			{
				switch (num2)
				{
				case 0:
					_E003 = ag.i[num];
					num2 = 2;
					continue;
				case 1:
					_E002 = _E000 - ag.h[num];
					num2 = 0;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	internal static void p(int _E000, out int _E001, out int _E002, out int _E003)
	{
		int num = Array.BinarySearch(ag.j, _E000);
		if (num < 0)
		{
			num = ~num - 1;
		}
		_E001 = num;
		while (true)
		{
			int num2 = 0;
			while (true)
			{
				switch (num2)
				{
				case 0:
					_E002 = _E000 - ag.j[num];
					num2 = 1;
					continue;
				case 1:
					_E003 = ag.k[num];
					num2 = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	internal static int[] q(int[] _E000, int _E001)
	{
		return c.u(_E000, _E001);
	}

	internal static int[] r(int[] _E000)
	{
		return c.u(_E000, 15);
	}

	internal static int s(int _E000)
	{
		return _E000 switch
		{
			16 => 2, 
			17 => 3, 
			18 => 7, 
			_ => 0, 
		};
	}

	internal static int[] t(int[] _E000, int _E001, int _E002)
	{
		ah ah2 = new ah();
		int num = 0;
		if (num != 0)
		{
			goto IL_000e;
		}
		goto IL_0175;
		IL_000e:
		if (_E000[_E001 + num] == 0 || 1 == 0)
		{
			int num2 = 0;
			while (true)
			{
				num2++;
				while (true)
				{
					int num3 = 1;
					while (true)
					{
						switch (num3)
						{
						case 0:
							goto IL_0044;
						case 1:
							goto IL_0051;
						case 2:
							goto IL_005c;
						case 3:
							goto IL_006a;
						}
						break;
						IL_006a:
						if (false)
						{
							goto end_IL_003f;
						}
						goto IL_0072;
						IL_005c:
						if (_E000[_E001 + num + num2] == 0)
						{
							goto end_IL_003f;
						}
						num3 = 3;
						continue;
						IL_0044:
						if (num2 < 138)
						{
							num3 = 2;
							continue;
						}
						goto IL_0072;
						IL_0051:
						if (num + num2 < _E002)
						{
							num3 = 0;
							continue;
						}
						goto IL_0072;
						IL_0072:
						if (num2 < 3)
						{
							if (num2 >= 1)
							{
								ah2.x(0);
							}
							if (num2 >= 2)
							{
								ah2.x(0);
							}
						}
						else if (num2 < 11)
						{
							ah2.x(17);
							ah2.x(num2 - 3);
						}
						else
						{
							ah2.x(18);
							ah2.x(num2 - 11);
						}
						num += num2;
						goto end_IL_0022;
					}
					continue;
					end_IL_003f:
					break;
				}
				continue;
				end_IL_0022:
				break;
			}
		}
		else
		{
			int num4 = _E000[_E001 + num++];
			int num6 = default;
			while (true)
			{
				int num5 = 2;
				while (true)
				{
					switch (num5)
					{
					case 0:
						goto IL_00ef;
					case 1:
						num6 = 0;
						num5 = 0;
						continue;
					case 2:
						ah2.x(num4);
						num5 = 1;
						continue;
					case 3:
						goto IL_010d;
					}
					break;
					IL_00ef:
					if (num6 != 0)
					{
						num5 = 3;
						continue;
					}
					goto IL_0113;
					IL_0143:
					int num7 = 1;
					goto IL_012c;
					IL_0113:
					if (num + num6 < _E002 && num6 < 6)
					{
						if (_E000[_E001 + num + num6] == num4)
						{
							goto IL_010d;
						}
						goto IL_0143;
					}
					goto IL_0158;
					IL_012c:
					while (true)
					{
						switch (num7)
						{
						case 0:
							ah2.x(num6 - 3);
							num7 = 3;
							continue;
						case 1:
							goto IL_0158;
						case 2:
							ah2.x(16);
							num7 = 0;
							continue;
						case 3:
							goto IL_0170;
						}
						break;
					}
					goto IL_0143;
					IL_0170:
					num += num6;
					goto end_IL_00ea;
					IL_010d:
					num6++;
					goto IL_0113;
					IL_0158:
					if (num6 < 3)
					{
						goto end_IL_00ea;
					}
					num7 = 2;
					goto IL_012c;
				}
				continue;
				end_IL_00ea:
				break;
			}
		}
		goto IL_0175;
		IL_0175:
		if (num >= _E002)
		{
			return ah2.y();
		}
		goto IL_000e;
	}
}
