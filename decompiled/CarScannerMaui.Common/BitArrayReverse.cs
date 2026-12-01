using System.Collections;

namespace CarScannerMaui.Common;

internal class BitArrayReverse
{
	private BitArray _ba;

	public bool this[int index]
	{
		get
		{
			return _ba[_ba.Length - 1 - index];
		}
		set
		{
			_ba[_ba.Length - 1 - index] = value;
		}
	}

	public BitArrayReverse(BitArray ba)
	{
		_ba = ba;
	}

	public BitArrayReverse(byte[] data)
	{
		_ba = new BitArray(data);
	}
}
