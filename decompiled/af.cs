using System.Collections.Generic;
using System.IO;
using System.Reflection;

internal sealed class af
{
	private delegate string a(int _E000);

	private sealed class b
	{
		private static readonly a a;

		public static readonly b b;

		private Dictionary<int, string> c;

		static b()
		{
			while (true)
			{
				int num = (-(-1813266348) >> 2) ^ 0x1B050FEB;
				while (true)
				{
					switch (num)
					{
					case 0:
						num = -(-16673540 ^ 0xFE6B03);
						continue;
					case 1:
						a = af.b;
						b = new b();
						num = -(~-349185171) ^ -349185172;
						continue;
					case 2:
						return;
					}
					break;
				}
			}
		}

		private b()
		{
			Stream stream = an.au(Assembly.GetExecutingAssembly().GetManifestResourceStream(a(~(0x10918903 ^ -277973252))));
			long length = default;
			BinaryReader binaryReader = default;
			while (true)
			{
				int num = -(~(-530553644 ^ -530553644));
				while (true)
				{
					switch (num)
					{
					case 0:
						c = new Dictionary<int, string>();
						num = -(-602731373 - -602731361 << 2) >> 4;
						continue;
					case 1:
						length = stream.Length;
						num = -(-176613979 - -176613977);
						continue;
					case 2:
						binaryReader = new BinaryReader(stream);
						num = ~(-1) >> 6;
						continue;
					case 3:
						while (stream.Position < length)
						{
							c.Add(((int)stream.Position + ~(-(-172650272 ^ -172650316))) ^ ~(-(0xE4972B5 ^ -528298273) ^ -288626992), binaryReader.ReadString());
						}
						return;
					}
					break;
				}
			}
		}

		public string f(int _E000)
		{
			return c[_E000];
		}
	}

	public static string a(int _E000)
	{
		return af.b.b.f(_E000);
	}

	public static string b(int _E000)
	{
		char[] array = "Þúçà÷".ToCharArray();
		int num = array.Length;
		while ((num -= (~(-196926073) + -531707048) ^ -334780975) >= 1081013759 - 45037977 + -455601233 - 580374549)
		{
			array[num] = (char)(array[num] ^ 0x8E ^ _E000);
		}
		return new string(array);
	}

	internal static int c(int value)
	{
		if (value != -((-463948332 >> 2) - -115987028))
		{
			switch (value - -(~1887 >> 5))
			{
			default:
				switch (value - (0x192FE84B ^ 0x192FE80E))
				{
				case 2:
					return ~(-((0x215BAB36 ^ 0x28F26C08) + -162121535));
				case 0:
					return ~(-1968 >> 4);
				}
				break;
			case 4:
				return 0x187CACAF ^ 0x187CACD6;
			case 6:
				return 246023762 - 617428492 + 371404602;
			case 0:
				return ~-504001731 + -504001730;
			case 5:
				return -288511676 ^ -288511675;
			case 1:
			case 2:
			case 3:
				break;
			}
			return 71070641 + 377900958 - 448971663 >> 6;
		}
		return -(868895131 - 544834874) + 324060264;
	}

	internal static int d(int value)
	{
		switch (value - (~-2753 >> 5))
		{
		default:
			if (value != (-342221268 ^ -342221112) << 3 >> 4)
			{
				break;
			}
			return ~(-586380092 ^ -712118604) - -142697068;
		case 5:
			return -(-167466975) ^ 0x9FB57DB;
		case 2:
			return ~(~77731447 - -77731459);
		case 7:
			return -(~-320346685 - 320346732) >> 4;
		case 0:
			return -(-(-328214879) + -328214889);
		case 3:
			return ~(-544407377 ^ -107463870) - -638925814;
		case 17:
			return ~(-415976284 ^ 0x18CB4B6D);
		case 18:
			return -(~(-12));
		case 11:
			return ~(-(0x2A0E6F4B ^ -705589060));
		case 14:
			return -((0x231FA605 ^ -589276475) >> 6);
		case 15:
			return ~((0x2F276EA6 ^ -650994143) - -166334313);
		case 10:
			return (-1972508416 >> 7) + 15410283;
		case 19:
			return ~(0x2E9B15 ^ 0x2E9B17);
		case 13:
			return ~(-(-483887328) - 483887343);
		case 1:
		case 4:
		case 6:
		case 8:
		case 9:
		case 12:
		case 16:
			break;
		}
		return -(~-2);
	}

	internal static int e(int value)
	{
		return (value - ((-(-472658753) ^ 0x1AD0C87C) + -117242568)) switch
		{
			0 => -(-682100248 + -13145734 - -695246003), 
			1 => -(-565376751 + 565376765), 
			3 => -(-(-118962999) + -118962992), 
			2 => -(0x22272E21 ^ -572993068), 
			6 => ~(-(-34690321) + -34689954) >> 4, 
			_ => ~(-333388313 - -236826252 + -210133915) - 306695976, 
		};
	}
}
