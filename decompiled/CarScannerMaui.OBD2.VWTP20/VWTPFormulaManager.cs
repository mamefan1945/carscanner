using System;
using CarScannerMaui.OBD2.PIDS;

namespace CarScannerMaui.OBD2.VWTP20;

internal static class VWTPFormulaManager
{
	private static double ShortSigned(byte A, byte B)
	{
		return (short)(A * 256 + B);
	}

	public static (double, UnitsHelper.Units) GetResult(byte formulaId, byte A, byte B)
	{
		switch (formulaId)
		{
		case 1:
			return (0.2 * (double)(int)A * (double)(int)B, UnitsHelper.Units.rpm);
		case 2:
			return ((double)(int)A * 0.002 * (double)(int)B, UnitsHelper.Units.percent);
		case 3:
			return (0.002 * (double)(int)A * (double)(int)B, UnitsHelper.Units.grads);
		case 4:
		{
			double num = (double)Math.Abs(B - 127) * 0.01 * (double)(int)A;
			if (num > 127.0)
			{
				return (num, UnitsHelper.Units.ATDC);
			}
			return (num, UnitsHelper.Units.BTDC);
		}
		case 5:
			return ((double)(A * (B - 100)) * 0.1, UnitsHelper.Units.celicium);
		case 6:
			return (0.001 * (double)(int)A * (double)(int)B, UnitsHelper.Units.volts);
		case 7:
			return (0.01 * (double)(int)A * (double)(int)B, UnitsHelper.Units.kmh);
		case 8:
			return (0.1 * (double)(int)A * (double)(int)B, UnitsHelper.Units.None);
		case 9:
			return ((double)(B - 127) * 0.02 * (double)(int)A, UnitsHelper.Units.grads);
		case 10:
			if (B == 0)
			{
				return (0.0, UnitsHelper.Units.None);
			}
			return (1.0, UnitsHelper.Units.None);
		case 11:
			return (0.0001 * (double)(int)A * (double)(B - 128) + 1.0, UnitsHelper.Units.None);
		case 12:
			return (0.001 * (double)(int)A * (double)(int)B, UnitsHelper.Units.Ohm);
		case 13:
			return ((double)(B - 127) * 0.001 * (double)(int)A, UnitsHelper.Units.mm);
		case 14:
			return (0.005 * (double)(int)A * (double)(int)B, UnitsHelper.Units.bar);
		case 15:
			return (0.01 * (double)(int)A * (double)(int)B, UnitsHelper.Units.ms);
		case 16:
			return (long.Parse(Convert.ToString(A, 2).PadLeft(8, '0') + Convert.ToString(B, 2).PadLeft(8, '0')), UnitsHelper.Units.None);
		case 17:
			return (A * 256 + B, UnitsHelper.Units.None);
		case 18:
			return (0.04 * (double)(int)A * (double)(int)B, UnitsHelper.Units.mbar);
		case 19:
			return ((double)(A * B) * 0.01, UnitsHelper.Units.liters);
		case 20:
			return (A * (B - 128) / 128, UnitsHelper.Units.percent);
		case 21:
			return (0.001 * (double)(int)A * (double)(int)B, UnitsHelper.Units.volts);
		case 22:
			return (0.001 * (double)(int)A * (double)(int)B, UnitsHelper.Units.ms);
		case 23:
			return (B / 256 * A, UnitsHelper.Units.percent);
		case 24:
			return (0.001 * (double)(int)A * (double)(int)B, UnitsHelper.Units.A);
		case 25:
			return ((double)(int)B * 1.421 + (double)(A / 182), UnitsHelper.Units.grams_sec);
		case 26:
			return (B - A, UnitsHelper.Units.celicium);
		case 27:
		{
			double num8 = (double)Math.Abs(B - 128) * 0.01 * (double)(int)A;
			if (num8 < 128.0)
			{
				return (num8, UnitsHelper.Units.ATDC);
			}
			return (num8, UnitsHelper.Units.BTDC);
		}
		case 28:
			return (B - A, UnitsHelper.Units.None);
		case 29:
			if (B < A)
			{
				return (1.0, UnitsHelper.Units.None);
			}
			return (2.0, UnitsHelper.Units.None);
		case 30:
			return (B / 12 - A, UnitsHelper.Units.grads_CS);
		case 31:
			return (B / 2560 - A, UnitsHelper.Units.celicium);
		case 32:
			if (B > 128)
			{
				return (B - 256, UnitsHelper.Units.None);
			}
			return ((int)B, UnitsHelper.Units.None);
		case 33:
			if (A == 0)
			{
				return (100 * B, UnitsHelper.Units.percent);
			}
			return (100 * B / A, UnitsHelper.Units.percent);
		case 34:
			return ((double)(B - 128) * 0.01 * (double)(int)A, UnitsHelper.Units.kW);
		case 35:
			return (0.01 * (double)(int)A * (double)(int)B, UnitsHelper.Units.Lh);
		case 36:
			return (A * 2560 + B * 10, UnitsHelper.Units.km);
		case 37:
			return (A * 256 + B, UnitsHelper.Units.None);
		case 38:
			return ((double)(B - 128) * 0.001 * (double)(int)A, UnitsHelper.Units.grads_CS);
		case 39:
			return (B / 256 * A, UnitsHelper.Units.mg_hour);
		case 40:
			return ((double)(int)B * 0.1 + 25.5 * (double)(int)A - 400.0, UnitsHelper.Units.A);
		case 41:
			return (B + A * 255, UnitsHelper.Units.Ah);
		case 42:
			return ((double)(int)B * 0.1 + 25.5 * (double)(int)A - 400.0, UnitsHelper.Units.kW);
		case 43:
			return ((double)(int)B * 0.1 + 25.5 * (double)(int)A, UnitsHelper.Units.volts);
		case 44:
			return (A * 60 + B, UnitsHelper.Units.minutes);
		case 45:
			return (0.1 * (double)(int)A * (double)(int)B / 100.0, UnitsHelper.Units.None);
		case 46:
			return ((double)(A * B - 3200) * 0.0027, UnitsHelper.Units.grads_CS);
		case 47:
			return ((B - 128) * A, UnitsHelper.Units.ms);
		case 48:
			return (B + A * 255, UnitsHelper.Units.None);
		case 49:
			return ((double)(B / 4) * 0.1 * (double)(int)A, UnitsHelper.Units.mg_hour);
		case 50:
			if (A == 0)
			{
				return ((double)(B - 128) / 0.01, UnitsHelper.Units.mbar);
			}
			return ((double)(B - 128) / 0.01 * (double)(int)A, UnitsHelper.Units.mbar);
		case 51:
			return ((B - 128) / 255 * A, UnitsHelper.Units.mg_hour);
		case 52:
			return ((double)(int)B * 0.02 * (double)(int)A - (double)(int)A, UnitsHelper.Units.Nm);
		case 53:
			return ((double)(B - 128) * 1.4222 + 0.006 * (double)(int)A, UnitsHelper.Units.grams_sec);
		case 54:
			return (A * 256 + B, UnitsHelper.Units.None);
		case 55:
			return (A * B / 200, UnitsHelper.Units.seconds);
		case 56:
			return (A * 256 + B, UnitsHelper.Units.None);
		case 57:
			return (A * 256 + B + 65536, UnitsHelper.Units.None);
		case 58:
			if (B > 128)
			{
				return (1.0225 * (double)(256 - B), UnitsHelper.Units.per_second);
			}
			return (1.0225 * (double)(int)B, UnitsHelper.Units.per_second);
		case 59:
			return ((A * 256 + B) / 32768, UnitsHelper.Units.None);
		case 60:
			return ((double)(A * 256 + B) * 0.01, UnitsHelper.Units.seconds);
		case 61:
			if (A == 0)
			{
				return (B - 128, UnitsHelper.Units.None);
			}
			return ((B - 128) / A, UnitsHelper.Units.None);
		case 62:
			return (0.256 * (double)(int)A * (double)(int)B, UnitsHelper.Units.per_second);
		case 63:
			return (long.Parse(Convert.ToString(A, 2).PadLeft(8, '0') + Convert.ToString(B, 2).PadLeft(8, '0')), UnitsHelper.Units.None);
		case 64:
			return (A + B, UnitsHelper.Units.Ohm);
		case 65:
			return (0.01 * (double)(int)A * (double)(B - 127), UnitsHelper.Units.mm);
		case 66:
			return ((double)(A * B) / 511.12, UnitsHelper.Units.volts);
		case 67:
			return ((double)(640 * A) + (double)(int)B * 2.5, UnitsHelper.Units.grads);
		case 68:
			return ((double)(256 * A + B) / 7.365, UnitsHelper.Units.grads_sec);
		case 69:
			return ((double)(256 * A + B) * 0.03254, UnitsHelper.Units.bar);
		case 70:
			return ((double)(256 * A + B) * 0.192, UnitsHelper.Units.m_sec2);
		case 71:
			return (A * B, UnitsHelper.Units.cm);
		case 72:
			return ((double)(int)A * 6.25 / 100.0 + (double)(int)B * 5.17 / 100.0, UnitsHelper.Units.volts);
		case 73:
			return ((double)(A * B) * 0.01, UnitsHelper.Units.Ohm);
		case 74:
			return ((double)(A * B) * 0.1, UnitsHelper.Units.None);
		case 75:
			return (A * B, UnitsHelper.Units.None);
		case 76:
			if (A > 0)
			{
				return ((A + 1) * 256 + B, UnitsHelper.Units.kOhm);
			}
			return ((int)B, UnitsHelper.Units.kOhm);
		case 78:
			return ((double)(int)B * 1.819, UnitsHelper.Units.grams_sec);
		case 79:
			return ((int)B, UnitsHelper.Units.None);
		case 80:
			return ((double)(A * 256 + B) * 0.01, UnitsHelper.Units.kOhm);
		case 81:
			return (ShortSigned(A, B) * (7.0 / 160.0), UnitsHelper.Units.grads);
		case 82:
			return (ShortSigned(A, B) * 98.1 / 10000.0, UnitsHelper.Units.m_sec2);
		case 83:
			return (ShortSigned(A, B) * 0.01, UnitsHelper.Units.bar);
		case 84:
			if ((A & 0x80) == 128)
			{
				return (-24.909 + (double)(int)B * 0.0973, UnitsHelper.Units.m_sec2);
			}
			return ((double)(int)B * 0.0973, UnitsHelper.Units.m_sec2);
		case 85:
			return (ShortSigned(A, B) * 0.00286, UnitsHelper.Units.per_second);
		case 86:
			return ((double)(A * B) * 0.1, UnitsHelper.Units.A);
		case 87:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.per_second);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A) * 0.1, UnitsHelper.Units.per_second);
			}
			return ((double)(B * A) * 0.1 - 12.8, UnitsHelper.Units.per_second);
		case 88:
			return ((double)(A * B) * 0.01, UnitsHelper.Units.kOhm);
		case 90:
			return ((double)(A * B) * 0.1, UnitsHelper.Units.kg_h);
		case 91:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.grads);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A) * 0.1, UnitsHelper.Units.grads);
			}
			return ((double)(B * A) * 0.1 - 12.8, UnitsHelper.Units.grads);
		case 92:
			return (A * B, UnitsHelper.Units.km);
		case 93:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.Nm);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A) * 0.001, UnitsHelper.Units.Nm);
			}
			return ((double)(B * A) * 0.001 - 0.128, UnitsHelper.Units.Nm);
		case 94:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.Nm);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A) * 0.1, UnitsHelper.Units.Nm);
			}
			return ((double)(B * A) * 0.1 - 12.8, UnitsHelper.Units.Nm);
		case 95:
			return (A * 256 + B, UnitsHelper.Units.None);
		case 96:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.mbar);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A) * 0.1 + 12.8, UnitsHelper.Units.mbar);
			}
			return ((double)(B * A) * 0.1, UnitsHelper.Units.mbar);
		case 97:
			return (B * 5 - A * 5, UnitsHelper.Units.celicium);
		case 99:
			return (ShortSigned(A, B), UnitsHelper.Units.None);
		case 100:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.bar);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A) * 0.1 + 12.8, UnitsHelper.Units.bar);
			}
			return ((double)(B * A) * 0.1, UnitsHelper.Units.bar);
		case 101:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.l_per_mm);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A) * 0.001 + 0.128, UnitsHelper.Units.l_per_mm);
			}
			return ((double)(B * A) * 0.001, UnitsHelper.Units.l_per_mm);
		case 102:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.mm);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A) * 0.1 + 12.8, UnitsHelper.Units.mm);
			}
			return ((double)(B * A) * 0.1, UnitsHelper.Units.mm);
		case 103:
			return ((double)(int)A + (double)(int)B * 0.1, UnitsHelper.Units.volts);
		case 105:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.meters);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A) * 0.01 - 1.28, UnitsHelper.Units.meters);
			}
			return ((double)(B * A) * 0.01, UnitsHelper.Units.meters);
		case 106:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.kmh);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A) * 0.1 - 12.8, UnitsHelper.Units.kmh);
			}
			return ((double)(B * A) * 0.1, UnitsHelper.Units.kmh);
		case 107:
			return (A * 256 + B, UnitsHelper.Units.None);
		case 111:
			return (72 + (A * 256 + B) * 256, UnitsHelper.Units.km);
		case 112:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.grads);
			}
			if ((B & 0x80) != 128)
			{
				return ((double)((B & 0x7F) * A) * 0.001 - 0.128, UnitsHelper.Units.grads);
			}
			return ((double)(B * A) * 0.001, UnitsHelper.Units.grads);
		case 113:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.None);
			}
			if ((B & 0x80) != 128)
			{
				return ((double)((B & 0x7F) * A) * 0.01 - 1.28, UnitsHelper.Units.None);
			}
			return ((double)(B * A) * 0.01, UnitsHelper.Units.None);
		case 114:
			if (A == 0 && B == 0)
			{
				return (0.0, UnitsHelper.Units.None);
			}
			if ((B & 0x80) != 128)
			{
				return ((B & 0x7F) * A - 128, UnitsHelper.Units.meters);
			}
			return (B * A, UnitsHelper.Units.None);
		case 115:
			return (ShortSigned(A, B), UnitsHelper.Units.W);
		case 116:
			return (ShortSigned(A, B), UnitsHelper.Units.per_minute);
		case 117:
			if ((B & 0x80) == 128)
			{
				return ((double)(int)A * 0.64, UnitsHelper.Units.celicium);
			}
			return ((double)(int)A * -0.64, UnitsHelper.Units.celicium);
		case 119:
			return ((double)(A * B) * 0.01, UnitsHelper.Units.percent);
		case 120:
			return ((double)(A * B) * 1.412, UnitsHelper.Units.grads);
		case 121:
			return ((double)(B * 256 + A) * 0.5, UnitsHelper.Units.None);
		case 122:
			return ((double)(B * 256 + A) * 0.01 - 327.68, UnitsHelper.Units.None);
		case 124:
			return ((double)(A * B) * 0.1, UnitsHelper.Units.mA);
		case 125:
			return (A - B, UnitsHelper.Units.db);
		case 126:
			return (A - B, UnitsHelper.Units.None);
		case 128:
			return (A * B, UnitsHelper.Units.per_minute);
		case 129:
			return ((double)(A * B) * 0.00391, UnitsHelper.Units.percent);
		case 130:
			return ((double)(A * B) * 0.0003906, UnitsHelper.Units.A);
		case 132:
			return ((double)(A * B) * 0.5, UnitsHelper.Units.grads);
		case 133:
			return ((double)(A * B) * 39.06 / 10000.0, UnitsHelper.Units.volts);
		case 134:
			return (A * B, UnitsHelper.Units.kmh);
		case 135:
			return (A * B, UnitsHelper.Units.None);
		case 136:
			return (long.Parse(Convert.ToString(B, 2).PadLeft(8, '0')), UnitsHelper.Units.None);
		case 137:
			return ((double)(A * B) * 0.01, UnitsHelper.Units.ms);
		case 138:
			return ((double)(A * B) * 0.001, UnitsHelper.Units.volts);
		case 143:
			if (A == 0 || B == 0)
			{
				return (0.0, UnitsHelper.Units.grads);
			}
			if ((B & 0x80) == 128)
			{
				return ((B & 0x7F) * A / 100, UnitsHelper.Units.grads);
			}
			return ((double)(B * A / 100) - 12.8, UnitsHelper.Units.grads);
		case 144:
			if (B == 0 || A == 0)
			{
				return (0.0, UnitsHelper.Units.Lh);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A / 100) + 12.8, UnitsHelper.Units.Lh);
			}
			return (B * A / 100, UnitsHelper.Units.Lh);
		case 145:
			if (B == 0 || A == 0)
			{
				return (0.0, UnitsHelper.Units.liters100km);
			}
			if ((B & 0x80) == 128)
			{
				return ((double)((B & 0x7F) * A / 100) + 12.8, UnitsHelper.Units.liters100km);
			}
			return (B * A / 100, UnitsHelper.Units.liters100km);
		case 147:
			if ((B & 0x80) == 128)
			{
				return (255 - A, UnitsHelper.Units.percent);
			}
			return (-A, UnitsHelper.Units.percent);
		case 148:
			if ((B & 0x80) == 128)
			{
				return ((B & 0xF) * 2, UnitsHelper.Units.None);
			}
			return (-(A * 32), UnitsHelper.Units.None);
		case 149:
		{
			if ((B & 0x80) == 128)
			{
				int num6 = B & 0xF;
				return ((double)(int)A * 2.8 + 0.4 * (double)num6, UnitsHelper.Units.celicium);
			}
			int num7 = B & 0xF;
			return (A * -10 + num7, UnitsHelper.Units.celicium);
		}
		case 150:
		{
			if ((B & 0x80) == 128)
			{
				int num4 = B & 0xF;
				return ((double)(int)A * 0.0056 + (double)num4 * 1.42, UnitsHelper.Units.grams_sec);
			}
			int num5 = B & 0xF;
			return (182.04 + (double)(int)A * 0.0056 + (double)num5 * 1.42, UnitsHelper.Units.grams_sec);
		}
		case 151:
		{
			if ((B & 0x80) == 128)
			{
				return ((double)(A * B) * 0.01, UnitsHelper.Units.grads_CS);
			}
			int num3 = B & 0xF;
			return ((double)(int)A * 1.28 + (double)num3 * 0.02, UnitsHelper.Units.grads_CS);
		}
		case 152:
		{
			if ((B & 0x80) == 128)
			{
				return ((double)(int)B * 0.025 + (double)(int)A * 3.2, UnitsHelper.Units.mg);
			}
			int num2 = B & 0xF;
			return ((double)(A * num2) * 0.025, UnitsHelper.Units.mg);
		}
		case 153:
			if ((B & 0x80) == 128)
			{
				return ((double)(A * B) * 0.004, UnitsHelper.Units.mg);
			}
			return ((double)(int)A * -0.5 + (double)(int)B * 0.0078, UnitsHelper.Units.mg);
		case 154:
			return (A * B, UnitsHelper.Units.grads);
		case 155:
			return ((double)(int)A * 2.55 - 90.0, UnitsHelper.Units.grads);
		case 156:
			return (A * 256 + B, UnitsHelper.Units.cm);
		case 157:
			return (ShortSigned(A, B), UnitsHelper.Units.cm);
		case 158:
			return (A * 256 + B * 10 / 1000, UnitsHelper.Units.kmh);
		case 159:
			return ((double)(B * 256 + A) * 0.1 - 3251.2, UnitsHelper.Units.celicium);
		case 162:
			return ((double)(A * B) * 0.448, UnitsHelper.Units.grads);
		case 163:
			return (A * 60 + B, UnitsHelper.Units.minutes);
		case 164:
			return ((int)B, UnitsHelper.Units.percent);
		case 165:
			return (B * 256 + A - 32768, UnitsHelper.Units.mA);
		case 166:
			return ((double)(A * 640) + (double)(int)B * 2.5, UnitsHelper.Units.grads_sec);
		case 167:
			return (A * B * 10 / 10000, UnitsHelper.Units.mOhm);
		case 168:
			return ((double)(int)B * 0.01 + (double)(int)A * 2.56, UnitsHelper.Units.percent);
		case 169:
			return (200 + A * B, UnitsHelper.Units.mV);
		case 170:
			return ((double)(A * B) * 3.91 / 10000.0, UnitsHelper.Units.gramms);
		case 171:
			return ((double)(A * B) * 39.1 / 10000.0, UnitsHelper.Units.gramms);
		case 172:
			return (A * B, UnitsHelper.Units.mg_km);
		case 173:
			return ((double)(A * B) * 0.1, UnitsHelper.Units.mg_sec);
		case 174:
			return ((double)(A * B) * 0.001, UnitsHelper.Units.liters100km);
		case 175:
			return ((double)(A * B) * 0.5 * 0.01, UnitsHelper.Units.bar);
		case 176:
			return ((double)(A * B) * 0.1, UnitsHelper.Units.ppm);
		case 177:
			return (A * 256 + B - 32768, UnitsHelper.Units.Nm);
		case 178:
			return ((double)(int)A * 30.2 + (double)(int)B * 0.118 - 3855.1, UnitsHelper.Units.grads_sec);
		case 179:
			return (A * 2560 + B * 10, UnitsHelper.Units.None);
		case 180:
			return (A * B * 156 / 40000, UnitsHelper.Units.kg_h);
		case 181:
			return (A * B / 1000, UnitsHelper.Units.mg_sec);
		default:
			return (long.Parse(formulaId.ToString("000") + A.ToString("000") + B.ToString("000")), UnitsHelper.Units.None);
		}
	}
}
