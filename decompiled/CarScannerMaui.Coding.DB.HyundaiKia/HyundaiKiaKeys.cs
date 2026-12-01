namespace CarScannerMaui.Coding.DB.HyundaiKia;

internal static class HyundaiKiaKeys
{
	internal static byte[] AbsSportageQL(byte[] seed)
	{
		if (seed == null || seed.Length != 2)
		{
			return new byte[0];
		}
		int num = seed[1] >> 4;
		num--;
		int num2 = (seed[0] * 256 + seed[1]) * 8 + num;
		return new byte[2]
		{
			(byte)(num2 >> 8),
			(byte)(num2 & 0xFF)
		};
	}
}
