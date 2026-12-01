using System;
using System.Reflection;

[DefaultMember("Item")]
internal class ah
{
	private int[] a;

	private int l;

	public int b => l;

	// C# has no syntax for parameterized property 'c'.
	public int get_c(int index)
	{
		return a[index];
	}

	public ah()
	{
		a = new int[16];
	}

	public int x(int _E000)
	{
		if (l == a.Length)
		{
			int[] destinationArray = default;
			while (true)
			{
				int num = 0;
				while (true)
				{
					switch (num)
					{
					case 0:
						destinationArray = new int[l * 2];
						num = 1;
						continue;
					case 1:
						Array.Copy(a, 0, destinationArray, 0, l);
						num = 2;
						continue;
					case 2:
						goto end_IL_0025;
					}
					break;
				}
				continue;
				end_IL_0025:
				break;
			}
			a = destinationArray;
		}
		a[l] = _E000;
		return l++;
	}

	public int[] y()
	{
		int[] array = new int[l];
		Array.Copy(a, 0, array, 0, l);
		return array;
	}

	internal static int z(int value)
	{
		switch (value - ~(-(-183276688 ^ -183276772)))
		{
		default:
			if (value != (-(-998476589 ^ -409283299) ^ -602317233))
			{
				break;
			}
			return -(519142192 + -371510156) + 147632060;
		case 6:
			return -(-(-512 >> 7) << 3);
		case 0:
			return -(814417562 + -569203416) + 245214116;
		case 8:
			return -(-933120480 + 613456008) ^ -319664453;
		case 2:
			return -(-108) >> 2;
		case 3:
			return ~(-118759009 ^ -118758816) >> 7;
		case 1:
			return ~(~(-29) >> 1);
		case 4:
		case 5:
		case 7:
			break;
		}
		return ~(-(0x294E5DC1 ^ 0x294E5DC1) >> 6 << 6);
	}
}
