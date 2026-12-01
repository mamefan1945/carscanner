using System;
using System.Security.Cryptography;

internal sealed class ao : SymmetricAlgorithm
{
	private sealed class a : ICryptoTransform, IDisposable
	{
		private readonly byte[] m_a;

		private readonly int l;

		private readonly PaddingMode m;

		private readonly byte[] b = new byte[16];

		private readonly byte[] c = new byte[16];

		private readonly byte[] n = new byte[16];

		private readonly byte[] o = new byte[16];

		private bool p;

		public bool CanReuseTransform => false;

		public bool CanTransformMultipleBlocks => true;

		public int InputBlockSize => 16;

		public int OutputBlockSize => 16;

		private bool d
		{
			get
			{
				if (m != PaddingMode.None)
				{
					return m != PaddingMode.Zeros;
				}
				return false;
			}
		}

		public a(byte[] _E000, byte[] _E001, PaddingMode _E002)
		{
			if (_E000.Length != 16)
			{
				while (true)
				{
					int num = 1;
					while (true)
					{
						switch (num)
						{
						case 0:
							goto IL_005a;
						case 1:
							goto IL_0065;
						case 2:
							throw new CryptographicException("Invalid key size.");
						}
						break;
						IL_0065:
						if (_E000.Length == 24)
						{
							goto end_IL_0056;
						}
						num = 0;
						continue;
						IL_005a:
						if (_E000.Length == 32)
						{
							goto end_IL_0056;
						}
						num = 2;
					}
					continue;
					end_IL_0056:
					break;
				}
			}
			if (_E001.Length != 16)
			{
				throw new CryptographicException("Invalid initialization vector size.");
			}
			m = _E002;
			while (true)
			{
				int num2 = 1;
				while (true)
				{
					switch (num2)
					{
					case 0:
						m_a = bf(_E000, l);
						num2 = 2;
						continue;
					case 1:
						l = _E000.Length / 4 + 6;
						num2 = 0;
						continue;
					case 2:
						Buffer.BlockCopy(_E001, 0, b, 0, 16);
						num2 = 3;
						continue;
					case 3:
						return;
					}
					break;
				}
			}
		}

		public void Dispose()
		{
			Array.Clear(m_a, 0, m_a.Length);
			Array.Clear(b, 0, b.Length);
		}

		public int TransformBlock(byte[] _E000, int _E001, int _E002, byte[] _E003, int _E004)
		{
			if (_E002 % 16 != 0 && 0 == 0)
			{
				throw new CryptographicException("Input length is not a whole number of blocks.");
			}
			if (_E002 == 0 || 1 == 0)
			{
				return 0;
			}
			if (!d || 1 == 0)
			{
				return be(_E000, _E001, _E002, _E003, _E004);
			}
			int num = 0;
			if (p && 0 == 0)
			{
				num += be(o, 0, 16, _E003, _E004);
			}
			num += be(_E000, _E001, _E002 - 16, _E003, _E004 + num);
			while (true)
			{
				int num2 = 0;
				while (true)
				{
					switch (num2)
					{
					case 0:
						Buffer.BlockCopy(_E000, _E001 + _E002 - 16, o, 0, 16);
						num2 = 1;
						continue;
					case 1:
						p = true;
						num2 = 2;
						continue;
					case 2:
						return num;
					}
					break;
				}
			}
		}

		public byte[] TransformFinalBlock(byte[] _E000, int _E001, int _E002)
		{
			int num = ((d && 0 == 0 && (p ? 1 : 0) != 0) ? 16 : 0);
			int num2 = num + _E002;
			if (num2 == 0 || 1 == 0)
			{
				return new byte[0];
			}
			byte[] array = new byte[num2];
			int num3 = 0;
			if (num != 0 && 0 == 0)
			{
				num3 += be(o, 0, 16, array, 0);
				p = false;
			}
			if (_E002 != 0 && 0 == 0)
			{
				be(_E000, _E001, _E002, array, num3);
			}
			if (!d || 1 == 0)
			{
				return array;
			}
			int num4 = array[^1];
			while (true)
			{
				int num5 = 1;
				while (true)
				{
					switch (num5)
					{
					case 0:
					{
						if (num4 > array.Length)
						{
							num5 = 3;
							continue;
						}
						byte[] array2 = new byte[array.Length - num4];
						Buffer.BlockCopy(array, 0, array2, 0, array2.Length);
						return array2;
					}
					case 1:
						if (num4 > 0)
						{
							num5 = 2;
							continue;
						}
						goto case 3;
					case 2:
						if (num4 <= 16)
						{
							num5 = 0;
							continue;
						}
						goto case 3;
					case 3:
						throw new CryptographicException("Invalid padding.");
					}
					break;
				}
			}
		}

		private int be(byte[] _E000, int _E001, int _E002, byte[] _E003, int _E004)
		{
			if (_E002 % 16 != 0 && 0 == 0)
			{
				throw new CryptographicException("Input length is not a whole number of blocks.");
			}
			int num = 0;
			int num6 = default;
			int num4 = default;
			while (true)
			{
				int num2 = 2;
				while (true)
				{
					switch (num2)
					{
					case 0:
						if (num6 != 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_0127;
					case 1:
						Buffer.BlockCopy(_E000, _E001 + num6, c, 0, 16);
						num2 = 3;
						continue;
					case 2:
						num6 = 0;
						num2 = 0;
						continue;
					case 3:
						{
							while (true)
							{
								int num3 = 1;
								while (true)
								{
									switch (num3)
									{
									case 0:
										_E003[_E004 + num + num4] = (byte)(n[num4] ^ b[num4]);
										num3 = 5;
										continue;
									case 1:
										Buffer.BlockCopy(c, 0, n, 0, 16);
										num3 = 2;
										continue;
									case 2:
										bg(n);
										num3 = 4;
										continue;
									case 3:
										if (num4 != 0)
										{
											num3 = 0;
											continue;
										}
										goto IL_00df;
									case 4:
										num4 = 0;
										num3 = 3;
										continue;
									case 5:
										{
											num4++;
											goto IL_00df;
										}
										IL_00df:
										if (num4 >= 16)
										{
											goto end_IL_0082;
										}
										goto case 0;
									}
									break;
								}
								continue;
								end_IL_0082:
								break;
							}
							while (true)
							{
								int num5 = 0;
								while (true)
								{
									switch (num5)
									{
									case 0:
										Buffer.BlockCopy(c, 0, b, 0, 16);
										num5 = 1;
										continue;
									case 1:
										num += 16;
										num5 = 2;
										continue;
									case 2:
										goto end_IL_00f9;
									}
									break;
								}
								continue;
								end_IL_00f9:
								break;
							}
							num6 += 16;
							goto IL_0127;
						}
						IL_0127:
						if (num6 >= _E002)
						{
							return num;
						}
						goto case 1;
					}
					break;
				}
			}
		}

		private static byte[] bf(byte[] _E000, int _E001)
		{
			int num = _E000.Length / 4;
			int num4 = default;
			byte[] array = default;
			int num3 = default;
			byte[] array2 = default;
			int num7 = default;
			while (true)
			{
				int num2 = 0;
				while (true)
				{
					switch (num2)
					{
					case 0:
						num4 = 4 * (_E001 + 1);
						num2 = 1;
						continue;
					case 1:
						array = new byte[num4 * 4];
						num2 = 4;
						continue;
					case 2:
						num3 = num;
						num2 = 5;
						continue;
					case 3:
						array2 = new byte[4];
						num2 = 2;
						continue;
					case 4:
						Buffer.BlockCopy(_E000, 0, array, 0, _E000.Length);
						num2 = 3;
						continue;
					case 5:
						while (num3 < num4)
						{
							Buffer.BlockCopy(array, (num3 - 1) * 4, array2, 0, 4);
							if (num3 % num == 0 || 1 == 0)
							{
								byte b2 = array2[0];
								while (true)
								{
									int num5 = 0;
									while (true)
									{
										switch (num5)
										{
										case 0:
											array2[0] = ao.l[array2[1]];
											num5 = 4;
											continue;
										case 1:
											array2[0] ^= ao.b[num3 / num - 1];
											num5 = 5;
											continue;
										case 2:
											array2[2] = ao.l[array2[3]];
											num5 = 3;
											continue;
										case 3:
											array2[3] = ao.l[b2];
											num5 = 1;
											continue;
										case 4:
											array2[1] = ao.l[array2[2]];
											num5 = 2;
											continue;
										case 5:
											goto end_IL_00b6;
										}
										break;
									}
									continue;
									end_IL_00b6:
									break;
								}
							}
							else if (num > 6 && num3 % num == 4)
							{
								while (true)
								{
									int num6 = 1;
									while (true)
									{
										switch (num6)
										{
										case 0:
											array2[num7] = ao.l[array2[num7]];
											num6 = 3;
											continue;
										case 1:
											num7 = 0;
											num6 = 2;
											continue;
										case 2:
											if (num7 != 0)
											{
												num6 = 0;
												continue;
											}
											goto IL_0173;
										case 3:
											{
												num7++;
												goto IL_0173;
											}
											IL_0173:
											if (num7 >= 4)
											{
												goto end_IL_0144;
											}
											goto case 0;
										}
										break;
									}
									continue;
									end_IL_0144:
									break;
								}
							}
							int num8 = 0;
							if (num8 != 0)
							{
								goto IL_017f;
							}
							goto IL_019f;
							IL_017f:
							array[num3 * 4 + num8] = (byte)(array[(num3 - num) * 4 + num8] ^ array2[num8]);
							num8++;
							goto IL_019f;
							IL_019f:
							if (num8 >= 4)
							{
								num3++;
								continue;
							}
							goto IL_017f;
						}
						return array;
					}
					break;
				}
			}
		}

		private void bg(byte[] _E000)
		{
			bh(_E000, l);
			for (int num = l - 1; num >= 1; num--)
			{
				bj(_E000);
				while (true)
				{
					int num2 = 2;
					while (true)
					{
						switch (num2)
						{
						case 0:
							bh(_E000, num);
							num2 = 1;
							continue;
						case 1:
							bk(_E000);
							num2 = 3;
							continue;
						case 2:
							bi(_E000);
							num2 = 0;
							continue;
						case 3:
							goto end_IL_0036;
						}
						break;
					}
					continue;
					end_IL_0036:
					break;
				}
			}
			bj(_E000);
			while (true)
			{
				int num3 = 1;
				while (true)
				{
					switch (num3)
					{
					case 0:
						bh(_E000, 0);
						num3 = 2;
						continue;
					case 1:
						bi(_E000);
						num3 = 0;
						continue;
					case 2:
						return;
					}
					break;
				}
			}
		}

		private void bh(byte[] _E000, int _E001)
		{
			int num = _E001 * 16;
			int num3 = default;
			while (true)
			{
				int num2 = 1;
				while (true)
				{
					switch (num2)
					{
					case 0:
						_E000[num3] ^= m_a[num + num3];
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
						goto IL_004d;
					case 3:
						{
							num3++;
							goto IL_004d;
						}
						IL_004d:
						if (num3 >= 16)
						{
							return;
						}
						goto case 0;
					}
					break;
				}
			}
		}

		private static void bi(byte[] _E000)
		{
			int num = 0;
			while (true)
			{
				int num2 = 0;
				while (true)
				{
					switch (num2)
					{
					case 0:
						if (num != 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_0036;
					case 1:
						_E000[num] = ao.m[_E000[num]];
						num2 = 2;
						continue;
					case 2:
						{
							num++;
							goto IL_0036;
						}
						IL_0036:
						if (num >= 16)
						{
							return;
						}
						goto case 1;
					}
					break;
				}
			}
		}

		private static void bj(byte[] _E000)
		{
			byte b2 = _E000[13];
			while (true)
			{
				int num = 7;
				while (true)
				{
					switch (num)
					{
					case 0:
						_E000[10] = b2;
						num = 12;
						continue;
					case 1:
						_E000[5] = _E000[1];
						num = 8;
						continue;
					case 2:
						_E000[2] = _E000[10];
						num = 0;
						continue;
					case 3:
						_E000[9] = _E000[5];
						num = 1;
						continue;
					case 4:
						b2 = _E000[3];
						num = 13;
						continue;
					case 5:
						_E000[6] = _E000[14];
						num = 14;
						continue;
					case 6:
						_E000[7] = _E000[11];
						num = 11;
						continue;
					case 7:
						_E000[13] = _E000[9];
						num = 3;
						continue;
					case 8:
						_E000[1] = b2;
						num = 10;
						continue;
					case 9:
						_E000[15] = b2;
						num = 15;
						continue;
					case 10:
						b2 = _E000[2];
						num = 2;
						continue;
					case 11:
						_E000[11] = _E000[15];
						num = 9;
						continue;
					case 12:
						b2 = _E000[6];
						num = 5;
						continue;
					case 13:
						_E000[3] = _E000[7];
						num = 6;
						continue;
					case 14:
						_E000[14] = b2;
						num = 4;
						continue;
					case 15:
						return;
					}
					break;
				}
			}
		}

		private static void bk(byte[] _E000)
		{
			int num = 0;
			int num4 = default;
			byte b3 = default;
			byte b4 = default;
			byte b5 = default;
			byte b2 = default;
			while (true)
			{
				int num2 = 1;
				while (true)
				{
					switch (num2)
					{
					case 0:
						num4 = num * 4;
						num2 = 2;
						continue;
					case 1:
						if (num != 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0150;
					case 2:
						{
							while (true)
							{
								int num3 = 1;
								while (true)
								{
									switch (num3)
									{
									case 0:
										_E000[num4] = (byte)(ao.p[b3] ^ ao.n[b4] ^ ao.o[b5] ^ ao.c[b2]);
										num3 = 6;
										continue;
									case 1:
										b3 = _E000[num4];
										num3 = 2;
										continue;
									case 2:
										b4 = _E000[num4 + 1];
										num3 = 4;
										continue;
									case 3:
										_E000[num4 + 2] = (byte)(ao.o[b3] ^ ao.c[b4] ^ ao.p[b5] ^ ao.n[b2]);
										num3 = 5;
										continue;
									case 4:
										b5 = _E000[num4 + 2];
										num3 = 7;
										continue;
									case 5:
										_E000[num4 + 3] = (byte)(ao.n[b3] ^ ao.o[b4] ^ ao.c[b5] ^ ao.p[b2]);
										num3 = 8;
										continue;
									case 6:
										_E000[num4 + 1] = (byte)(ao.c[b3] ^ ao.p[b4] ^ ao.n[b5] ^ ao.o[b2]);
										num3 = 3;
										continue;
									case 7:
										b2 = _E000[num4 + 3];
										num3 = 0;
										continue;
									case 8:
										goto end_IL_005e;
									}
									break;
								}
								continue;
								end_IL_005e:
								break;
							}
							num++;
							goto IL_0150;
						}
						IL_0150:
						if (num >= 4)
						{
							return;
						}
						goto case 0;
					}
					break;
				}
			}
		}
	}

	private static readonly byte[] l = az();

	private static readonly byte[] m;

	private static readonly byte[] b;

	private static readonly byte[] c;

	private static readonly byte[] n;

	private static readonly byte[] o;

	private static readonly byte[] p;

	public ao()
	{
		LegalKeySizesValue = new KeySizes[1]
		{
			new KeySizes(128, 256, 64)
		};
		while (true)
		{
			int num = 3;
			while (true)
			{
				switch (num)
				{
				case 0:
					FeedbackSizeValue = 128;
					num = 5;
					continue;
				case 1:
					KeySizeValue = 256;
					num = 0;
					continue;
				case 2:
					PaddingValue = PaddingMode.PKCS7;
					num = 6;
					continue;
				case 3:
					LegalBlockSizesValue = new KeySizes[1]
					{
						new KeySizes(128, 128, 0)
					};
					num = 4;
					continue;
				case 4:
					BlockSizeValue = 128;
					num = 1;
					continue;
				case 5:
					ModeValue = CipherMode.CBC;
					num = 2;
					continue;
				case 6:
					return;
				}
				break;
			}
		}
	}

	public override ICryptoTransform CreateDecryptor(byte[] _E000, byte[] _E001)
	{
		if (_E000 == null || 1 == 0)
		{
			throw new ArgumentNullException("key");
		}
		if (_E001 == null || 1 == 0)
		{
			throw new ArgumentNullException("iv");
		}
		if (ModeValue != CipherMode.CBC)
		{
			throw new CryptographicException("Only CBC mode is supported.");
		}
		return new a(_E000, _E001, PaddingValue);
	}

	public override ICryptoTransform CreateEncryptor(byte[] _E000, byte[] _E001)
	{
		throw new NotSupportedException("ManagedAes decrypts only.");
	}

	public override void GenerateIV()
	{
		IVValue = ax(16);
	}

	public override void GenerateKey()
	{
		KeyValue = ax(KeySizeValue / 8);
	}

	private static byte[] ax(int _E000)
	{
		byte[] array = new byte[_E000];
		new Random(Environment.TickCount).NextBytes(array);
		return array;
	}

	private static byte[] ay(byte[] _E000)
	{
		byte[] array = new byte[256];
		int num2 = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					array[_E000[num2]] = (byte)num2;
					num = 3;
					continue;
				case 1:
					num2 = 0;
					num = 2;
					continue;
				case 2:
					if (num2 != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0044;
				case 3:
					{
						num2++;
						goto IL_0044;
					}
					IL_0044:
					if (num2 >= 256)
					{
						return array;
					}
					goto case 0;
				}
				break;
			}
		}
	}

	private static byte[] az()
	{
		byte[] array = new byte[256];
		byte b2 = default;
		int num4 = default;
		int num3 = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					b2 = ba((byte)num4);
					num = 3;
					continue;
				case 1:
					num4 = 0;
					num = 2;
					continue;
				case 2:
					if (num4 != 0)
					{
						num = 0;
						continue;
					}
					goto IL_00d5;
				case 3:
					{
						while (true)
						{
							int num2 = 6;
							while (true)
							{
								switch (num2)
								{
								case 0:
									num3 ^= (b2 << 1) | (b2 >> 7);
									num2 = 4;
									continue;
								case 1:
									num3 ^= (b2 << 3) | (b2 >> 5);
									num2 = 2;
									continue;
								case 2:
									num3 ^= (b2 << 4) | (b2 >> 4);
									num2 = 5;
									continue;
								case 3:
									array[num4] = (byte)num3;
									num2 = 7;
									continue;
								case 4:
									num3 ^= (b2 << 2) | (b2 >> 6);
									num2 = 1;
									continue;
								case 5:
									num3 ^= 0x63;
									num2 = 3;
									continue;
								case 6:
									num3 = b2;
									num2 = 0;
									continue;
								case 7:
									goto end_IL_0072;
								}
								break;
							}
							continue;
							end_IL_0072:
							break;
						}
						num4++;
						goto IL_00d5;
					}
					IL_00d5:
					if (num4 >= 256)
					{
						return array;
					}
					goto case 0;
				}
				break;
			}
		}
	}

	private static byte ba(byte _E000)
	{
		if (_E000 == 0 || 1 == 0)
		{
			return 0;
		}
		int num = 1;
		while (true)
		{
			int num2 = 0;
			while (true)
			{
				switch (num2)
				{
				case 0:
					if (num == 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0044;
				case 1:
					if (bd(_E000, (byte)num) == 1)
					{
						num2 = 2;
						continue;
					}
					num++;
					goto IL_0044;
				case 2:
					{
						return (byte)num;
					}
					IL_0044:
					if (num >= 256)
					{
						return 0;
					}
					goto case 1;
				}
				break;
			}
		}
	}

	private static byte[] bb()
	{
		byte[] array = new byte[10];
		int num2 = default;
		byte b2 = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = 0;
					num = 3;
					continue;
				case 1:
					b2 = 1;
					num = 0;
					continue;
				case 2:
					b2 = bd(b2, 2);
					num = 5;
					continue;
				case 3:
					if (num2 != 0)
					{
						num = 4;
						continue;
					}
					goto IL_0058;
				case 4:
					array[num2] = b2;
					num = 2;
					continue;
				case 5:
					{
						num2++;
						goto IL_0058;
					}
					IL_0058:
					if (num2 >= array.Length)
					{
						return array;
					}
					goto case 4;
				}
				break;
			}
		}
	}

	private static byte[] bc(byte _E000)
	{
		byte[] array = new byte[256];
		int num2 = default;
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					array[num2] = bd((byte)num2, _E000);
					num = 3;
					continue;
				case 1:
					if (num2 != 0)
					{
						num = 0;
						continue;
					}
					goto IL_0048;
				case 2:
					num2 = 0;
					num = 1;
					continue;
				case 3:
					{
						num2++;
						goto IL_0048;
					}
					IL_0048:
					if (num2 >= 256)
					{
						return array;
					}
					goto case 0;
				}
				break;
			}
		}
	}

	private static byte bd(byte _E000, byte _E001)
	{
		int num = _E000;
		int num3 = default;
		int num4 = default;
		while (true)
		{
			int num2 = 2;
			while (true)
			{
				bool flag;
				switch (num2)
				{
				case 0:
					if (num3 != 0)
					{
						num2 = 1;
						continue;
					}
					goto IL_0072;
				case 1:
					if ((num4 & 1) != 0)
					{
						num2 = 4;
						continue;
					}
					if (1 == 0)
					{
						goto case 4;
					}
					goto IL_004b;
				case 2:
					num4 = _E001;
					num2 = 3;
					continue;
				case 3:
					num3 = 0;
					num2 = 0;
					continue;
				case 4:
					{
						num3 ^= num;
						goto IL_004b;
					}
					IL_004b:
					flag = (num & 0x80) != 0;
					num = (num << 1) & 0xFF;
					if (flag && 0 == 0)
					{
						num ^= 0x1B;
					}
					num4 >>= 1;
					goto IL_0072;
					IL_0072:
					if (num4 == 0 || 1 == 0)
					{
						return (byte)num3;
					}
					goto case 1;
				}
				break;
			}
		}
	}

	static ao()
	{
		while (true)
		{
			int num = 4;
			while (true)
			{
				switch (num)
				{
				case 0:
					p = bc(14);
					num = 6;
					continue;
				case 1:
					b = bb();
					num = 2;
					continue;
				case 2:
					c = bc(9);
					num = 5;
					continue;
				case 3:
					o = bc(13);
					num = 0;
					continue;
				case 4:
					m = ay(l);
					num = 1;
					continue;
				case 5:
					n = bc(11);
					num = 3;
					continue;
				case 6:
					return;
				}
				break;
			}
		}
	}
}
