using System;
using System.Security.Cryptography;

internal sealed class am : SymmetricAlgorithm, ICryptoTransform, IDisposable
{
	private Random l;

	public bool CanReuseTransform => true;

	public bool CanTransformMultipleBlocks => true;

	public int InputBlockSize => 16;

	public int OutputBlockSize => 16;

	public am()
	{
		l = new Random(DateTime.Now.Millisecond);
		while (true)
		{
			int num = 2;
			while (true)
			{
				switch (num)
				{
				case 0:
					BlockSize = 128;
					num = 4;
					continue;
				case 1:
					KeySize = 128;
					num = 3;
					continue;
				case 2:
					LegalKeySizesValue = new KeySizes[1]
					{
						new KeySizes(128, 128, 0)
					};
					num = 1;
					continue;
				case 3:
					LegalBlockSizesValue = new KeySizes[1]
					{
						new KeySizes(128, 128, 0)
					};
					num = 0;
					continue;
				case 4:
					return;
				}
				break;
			}
		}
	}

	public override ICryptoTransform CreateEncryptor(byte[] _E000, byte[] _E001)
	{
		_E000.CopyTo(Key, 0);
		_E001.CopyTo(IV, 0);
		return this;
	}

	public override ICryptoTransform CreateDecryptor(byte[] _E000, byte[] _E001)
	{
		_E000.CopyTo(Key, 0);
		_E001.CopyTo(IV, 0);
		return this;
	}

	public override void GenerateIV()
	{
		byte[] array = new byte[16];
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					IV = array;
					num = 2;
					continue;
				case 1:
					l.NextBytes(array);
					num = 0;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	public override void GenerateKey()
	{
		byte[] array = new byte[16];
		while (true)
		{
			int num = 1;
			while (true)
			{
				switch (num)
				{
				case 0:
					Key = array;
					num = 2;
					continue;
				case 1:
					l.NextBytes(array);
					num = 0;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	public int TransformBlock(byte[] _E000, int _E001, int _E002, byte[] _E003, int _E004)
	{
		int num = Key.Length;
		int num3 = default;
		int num5 = default;
		int num4 = default;
		while (true)
		{
			int num2 = 4;
			while (true)
			{
				switch (num2)
				{
				case 0:
					num3 = 0;
					num2 = 1;
					continue;
				case 1:
					if (num3 != 0)
					{
						num2 = 2;
						continue;
					}
					goto IL_007e;
				case 2:
					num5 = IV[num3 % num4];
					num2 = 3;
					continue;
				case 3:
					_E003[num3 + _E004] = (byte)(_E000[num3 + _E001] ^ Key[num5 % num]);
					num2 = 5;
					continue;
				case 4:
					num4 = IV.Length;
					num2 = 0;
					continue;
				case 5:
					{
						num3++;
						goto IL_007e;
					}
					IL_007e:
					if (num3 >= _E002)
					{
						return _E002;
					}
					goto case 2;
				}
				break;
			}
		}
	}

	public byte[] TransformFinalBlock(byte[] _E000, int _E001, int _E002)
	{
		byte[] array = new byte[_E002];
		TransformBlock(_E000, _E001, _E002, array, 0);
		return array;
	}
}
