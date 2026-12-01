using System;

namespace CarScannerMaui.Coding.DB.Haval;

internal class GWM_Calc
{
	public uint PolyL01 = 538986832u;

	internal const uint PolyL01_IP = 538986832u;

	internal const uint PolyL01_HUT = 1210078548u;

	internal const uint PolyL01_BCM = 541213517u;

	internal const uint PolyL01_CEM = 538986327u;

	internal const uint PolyL01_HUD = 680542776u;

	internal const uint PolyL01_TPMS = 1414548819u;

	internal const uint PolyL01_ABS = 541414224u;

	internal const uint PolyL01_ECM = 541410125u;

	internal const uint PolyL01_TCU = 2837021757u;

	internal const uint PolyL01_ESP = 541414224u;

	internal const uint PolyL01_KBCM = 1346719827u;

	internal const uint PolyL01_GW = 538986327u;

	internal const uint PolyL01_AC = 538984771u;

	internal const uint PolyL01_APS = 542396228u;

	internal const uint PolyL01_AWD = 553263699u;

	internal const uint PolyL01_CSA = 573131030u;

	internal const uint PolyL01_EPS = 1162879059u;

	internal const uint PolyL01_ESCL = 1163084620u;

	internal const uint PolyL01_F_PBOX = 572739602u;

	internal const uint PolyL01_R_PBOX = 573919304u;

	internal const uint PolyL01_IFC = 1179862593u;

	internal const uint PolyL01_RSDS_L = 1128416061u;

	internal const uint PolyL01_RSDS_R = 1128416061u;

	internal const uint PolyL01_TBOX = 1413631832u;

	internal const uint PolyL01_WPC = 542593091u;

	public int LfsrRounds = 35;

	private uint ComputeKeyFromSeed(uint seed)
	{
		uint num = seed;
		if (num != 0)
		{
			for (int i = 0; i < LfsrRounds; i++)
			{
				bool flag = (num & 0x80000000u) != 0;
				num <<= 1;
				if (flag)
				{
					num ^= PolyL01;
				}
			}
		}
		return num;
	}

	private uint ComputeKeyFromSeed(byte[] seedBytes)
	{
		if (seedBytes == null)
		{
			throw new ArgumentNullException("seedBytes");
		}
		if (seedBytes.Length != 4)
		{
			throw new ArgumentException("Seed must be exactly 4 bytes long.", "seedBytes");
		}
		uint seed = (uint)((seedBytes[0] << 24) | (seedBytes[1] << 16) | (seedBytes[2] << 8) | seedBytes[3]);
		return ComputeKeyFromSeed(seed);
	}

	public byte[] ComputeKeyBytesFromSeed(byte[] seedBytes)
	{
		uint num = ComputeKeyFromSeed(seedBytes);
		return new byte[4]
		{
			(byte)((num >> 24) & 0xFF),
			(byte)((num >> 16) & 0xFF),
			(byte)((num >> 8) & 0xFF),
			(byte)(num & 0xFF)
		};
	}
}
