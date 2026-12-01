using System.IO;
using Newtonsoft.Json;

namespace CarScannerMaui.DTC.VagDTC;

internal struct VagMicroItem(int VagCode, int U, int RU, int DE, int EN, int S)
{
	[JsonProperty("VC")]
	public int VagCode = VagCode;

	public int U = U;

	public int RU = RU;

	public int DE = DE;

	public int EN = EN;

	public int S = S;

	public static VagMicroItem ReadFromStream(Stream stream)
	{
		byte[] array = new byte[18];
		stream.Read(array, 0, array.Length);
		return new VagMicroItem(IntFrom3Byte(array[0], array[1], array[2]), IntFrom3Byte(array[3], array[4], array[5]), IntFrom3Byte(array[6], array[7], array[8]), IntFrom3Byte(array[9], array[10], array[11]), IntFrom3Byte(array[12], array[13], array[14]), IntFrom3Byte(array[15], array[16], array[17]));
	}

	public static int IntFrom3Byte(byte[] bytes)
	{
		return bytes[2] * 65536 + bytes[1] * 256 + bytes[0];
	}

	internal static int IntFrom3Byte(byte b0, byte b1, byte b2)
	{
		return b2 * 65536 + b1 * 256 + b0;
	}
}
