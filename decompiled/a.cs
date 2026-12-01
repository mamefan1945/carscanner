using System;
using System.IO;
using CarScannerMaui.Common;

[BabelRename]
public static class a
{
	private static int dictionary = 8388608;

	private static bool eos = false;

	private static g[] propIDs = new g[8]
	{
		g.DictionarySize,
		g.PosStateBits,
		g.LitContextBits,
		g.LitPosBits,
		g.Algorithm,
		g.NumFastBytes,
		g.MatchFinder,
		g.EndMarker
	};

	private static object[] properties = new object[8] { dictionary, 2, 3, 0, 2, 128, "bt4", eos };

	[BabelProtect]
	public static void a(Stream newInStream, Stream newOutStream)
	{
		q q2 = new q();
		byte[] array = default;
		long inSize = default;
		while (true)
		{
			int num = af.c(65);
			int num2 = -16;
			while (true)
			{
				switch (num2 ^ 0x39)
				{
				case -55:
					num ^= 0x3F;
					goto default;
				default:
					num2 = af.c(71);
					continue;
				case -57:
				{
					long num3;
					int num4;
					int num5;
					switch (num)
					{
					default:
						num2 = -15;
						continue;
					case -65:
						array = new byte[5];
						num = -1;
						break;
					case -64:
						if (newInStream.Read(array, 0, 5) != 5)
						{
							num = -2;
							break;
						}
						num3 = 0L;
						num4 = 0;
						if (num4 != 0)
						{
							goto IL_009f;
						}
						goto IL_00d1;
					case -63:
						{
							throw new Exception(af.a(23257));
						}
						IL_009f:
						num5 = newInStream.ReadByte();
						if (num5 < 0)
						{
							throw new Exception(af.a(23232));
						}
						num3 |= (long)((ulong)(byte)num5 << 8 * num4);
						num4++;
						goto IL_00d1;
						IL_00d1:
						if (num4 >= 8)
						{
							q2.SetDecoderProperties(array);
							while (true)
							{
								int num6 = af.c(65);
								while (true)
								{
									switch (num6 ^ 0x40)
									{
									case -65:
										q2.Code(newInStream, newOutStream, inSize, num3, null);
										num6 = -127;
										continue;
									case -64:
										inSize = newInStream.Length - newInStream.Position;
										num6 = -1;
										continue;
									case -63:
										return;
									}
									break;
								}
							}
						}
						goto IL_009f;
					}
					goto case -55;
				}
				case -56:
					break;
				}
				break;
			}
		}
	}
}
