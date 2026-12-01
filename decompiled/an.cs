using System;
using System.IO;
using System.Reflection;
using System.Security.Cryptography;

internal class an
{
	static an()
	{
	}

	public static Stream au(Stream _E000)
	{
		BinaryReader binaryReader = new BinaryReader(_E000);
		int num2 = default;
		int num3 = default;
		byte[] array2 = default;
		int num4 = default;
		byte[] array = default;
		MemoryStream memoryStream2 = default;
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					num2 = 0;
					num = 7;
					continue;
				case 1:
					num3 = binaryReader.ReadUInt16();
					num = 5;
					continue;
				case 2:
					array2 = new byte[num4];
					num = 6;
					continue;
				case 3:
					array[num2] ^= array2[num2 % num4];
					num = 9;
					continue;
				case 4:
					num4 = binaryReader.ReadByte();
					num = 2;
					continue;
				case 5:
					array = new byte[num3];
					num = 8;
					continue;
				case 6:
					binaryReader.Read(array2, 0, array2.Length);
					num = 0;
					continue;
				case 7:
					if (num2 != 0)
					{
						num = 3;
						continue;
					}
					goto IL_00cb;
				case 8:
					binaryReader.Read(array, 0, num3);
					num = 4;
					continue;
				case 9:
					{
						num2++;
						goto IL_00cb;
					}
					IL_00cb:
					if (num2 >= num3)
					{
						byte b2 = 0;
						SymmetricAlgorithm symmetricAlgorithm = null;
						BinaryReader binaryReader2 = new BinaryReader(new MemoryStream(array, writable: false));
						try
						{
							binaryReader2.ReadString();
							b2 = binaryReader2.ReadByte();
							byte b3 = binaryReader2.ReadByte();
							byte b4 = binaryReader2.ReadByte();
							int num5 = binaryReader2.ReadByte();
							byte[] array3 = new byte[num5];
							binaryReader2.Read(array3, 0, num5);
							if (b4 < 64)
							{
								binaryReader2.Read(array3, 0, num5);
							}
							else
							{
								byte[]? publicKey = Assembly.GetExecutingAssembly().GetName().GetPublicKey();
								if (publicKey == null || 1 == 0)
								{
									throw new InvalidOperationException();
								}
								Buffer.BlockCopy(publicKey, b4 + 12, array3, 0, num5);
							}
							symmetricAlgorithm = av(b3);
							while (true)
							{
								IL_0184:
								int num6 = 0;
								while (true)
								{
									switch (num6)
									{
									case 0:
										symmetricAlgorithm.IV = array2;
										num6 = 1;
										continue;
									case 1:
										symmetricAlgorithm.Key = array3;
										num6 = 2;
										continue;
									case 2:
										goto end_IL_0171;
									}
									goto IL_0184;
									continue;
									end_IL_0171:
									break;
								}
								break;
							}
						}
						finally
						{
							if (binaryReader2 != null && 0 == 0)
							{
								((IDisposable)binaryReader2).Dispose();
							}
						}
						MemoryStream memoryStream = new MemoryStream();
						if ((b2 & 2) != 0 && 0 == 0)
						{
							CryptoStream cryptoStream = new CryptoStream(binaryReader.BaseStream, symmetricAlgorithm.CreateDecryptor(), CryptoStreamMode.Read);
							try
							{
								aw(cryptoStream, memoryStream);
							}
							finally
							{
								if (cryptoStream != null && 0 == 0)
								{
									((IDisposable)cryptoStream).Dispose();
								}
							}
							if ((b2 & 1) != 0 && 0 == 0)
							{
								memoryStream.Position = 0L;
								while (true)
								{
									int num7 = 2;
									while (true)
									{
										switch (num7)
										{
										case 0:
											al.aa(memoryStream, memoryStream2);
											num7 = 1;
											continue;
										case 1:
											memoryStream = memoryStream2;
											num7 = 3;
											continue;
										case 2:
											memoryStream2 = new MemoryStream();
											num7 = 0;
											continue;
										case 3:
											goto end_IL_023a;
										}
										break;
									}
									continue;
									end_IL_023a:
									break;
								}
							}
						}
						else if (b2 == 1)
						{
							al.aa(binaryReader.BaseStream, memoryStream);
						}
						else
						{
							aw(binaryReader.BaseStream, memoryStream);
						}
						memoryStream.Position = 0L;
						return memoryStream;
					}
					goto case 3;
				}
				break;
			}
		}
	}

	public static SymmetricAlgorithm av(byte _E000)
	{
		return _E000 switch
		{
			1 => (SymmetricAlgorithm)DES.Create(), 
			2 => Aes.Create(), 
			3 => TripleDES.Create(), 
			4 => Rijndael.Create(), 
			5 => RC2.Create(), 
			6 => new am(), 
			7 => new ao(), 
			_ => throw new NotSupportedException($"Not supported encryption code {_E000}"), 
		};
	}

	public static void aw(Stream _E000, Stream _E001)
	{
		byte[] array = new byte[4096];
		while (true)
		{
			int num = _E000.Read(array, 0, array.Length);
			if (num <= 0)
			{
				break;
			}
			_E001.Write(array, 0, num);
		}
	}
}
