package defpackage;

import android.graphics.Color;
import androidx.core.graphics.ColorUtils;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yi {
    public final float a;
    public final float b;
    public final float c;
    public final float d;
    public final float e;
    public final float f;

    public yi(float f, float f2, float f3, float f4, float f5, float f6) {
        this.a = f;
        this.b = f2;
        this.c = f3;
        this.d = f4;
        this.e = f5;
        this.f = f6;
    }

    public static yi a(int i) {
        float[] fArr = new float[7];
        float[] fArr2 = new float[3];
        b(i, zd2.k, fArr, fArr2);
        return new yi(fArr2[0], fArr2[1], fArr[0], fArr[4], fArr[5], fArr[6]);
    }

    public static void b(int i, zd2 zd2Var, float[] fArr, float[] fArr2) {
        float fO = gw.o(Color.red(i));
        float fO2 = gw.o(Color.green(i));
        float fO3 = gw.o(Color.blue(i));
        float[][] fArr3 = gw.d;
        float[] fArr4 = fArr3[0];
        float f = (fArr4[2] * fO3) + (fArr4[1] * fO2) + (fArr4[0] * fO);
        fArr2[0] = f;
        float[] fArr5 = fArr3[1];
        float f2 = (fArr5[2] * fO3) + (fArr5[1] * fO2) + (fArr5[0] * fO);
        fArr2[1] = f2;
        float[] fArr6 = fArr3[2];
        float f3 = (fO3 * fArr6[2]) + (fO2 * fArr6[1]) + (fO * fArr6[0]);
        fArr2[2] = f3;
        float[][] fArr7 = gw.a;
        float[] fArr8 = fArr7[0];
        float f4 = (fArr8[2] * f3) + (fArr8[1] * f2) + (fArr8[0] * f);
        float[] fArr9 = fArr7[1];
        float f5 = (fArr9[2] * f3) + (fArr9[1] * f2) + (fArr9[0] * f);
        float[] fArr10 = fArr7[2];
        float f6 = (f3 * fArr10[2]) + (f2 * fArr10[1]) + (f * fArr10[0]);
        float[] fArr11 = zd2Var.g;
        float f7 = zd2Var.i;
        float f8 = zd2Var.d;
        float f9 = zd2Var.a;
        float f10 = fArr11[0] * f4;
        float f11 = fArr11[1] * f5;
        float f12 = fArr11[2] * f6;
        float f13 = zd2Var.h;
        float fPow = (float) Math.pow(((double) (Math.abs(f10) * f13)) / 100.0d, 0.42d);
        float fPow2 = (float) Math.pow(((double) (Math.abs(f11) * f13)) / 100.0d, 0.42d);
        float fPow3 = (float) Math.pow(((double) (Math.abs(f12) * f13)) / 100.0d, 0.42d);
        float fSignum = ((Math.signum(f10) * 400.0f) * fPow) / (fPow + 27.13f);
        float fSignum2 = ((Math.signum(f11) * 400.0f) * fPow2) / (fPow2 + 27.13f);
        float fSignum3 = ((Math.signum(f12) * 400.0f) * fPow3) / (fPow3 + 27.13f);
        double d = fSignum3;
        float f14 = ((float) (((((double) fSignum2) * (-12.0d)) + (((double) fSignum) * 11.0d)) + d)) / 11.0f;
        float f15 = ((float) (((double) (fSignum + fSignum2)) - (d * 2.0d))) / 9.0f;
        float f16 = fSignum2 * 20.0f;
        float f17 = ((21.0f * fSignum3) + ((fSignum * 20.0f) + f16)) / 20.0f;
        float f18 = (((fSignum * 40.0f) + f16) + fSignum3) / 20.0f;
        float fAtan2 = (((float) Math.atan2(f15, f14)) * 180.0f) / 3.1415927f;
        if (fAtan2 < qf.HUE_RED) {
            fAtan2 += 360.0f;
        } else if (fAtan2 >= 360.0f) {
            fAtan2 -= 360.0f;
        }
        float f19 = (3.1415927f * fAtan2) / 180.0f;
        float fPow4 = ((float) Math.pow((f18 * zd2Var.b) / f9, zd2Var.j * f8)) * 100.0f;
        float f20 = f9 + 4.0f;
        float fSqrt = (4.0f / f8) * ((float) Math.sqrt(fPow4 / 100.0f)) * f20 * f7;
        float fPow5 = ((float) Math.pow(1.64d - Math.pow(0.29d, zd2Var.f), 0.73d)) * ((float) Math.pow((((((((float) (Math.cos(((((double) (((double) fAtan2) < 20.14d ? fAtan2 + 360.0f : fAtan2)) * 3.141592653589793d) / 180.0d) + 2.0d) + 3.8d)) * 0.25f) * 3846.1538f) * zd2Var.e) * zd2Var.c) * ((float) Math.sqrt((f15 * f15) + (f14 * f14)))) / (f17 + 0.305f), 0.9d));
        float fSqrt2 = ((float) Math.sqrt(((double) fPow4) / 100.0d)) * fPow5;
        float f21 = fSqrt2 * f7;
        float fSqrt3 = ((float) Math.sqrt((fPow5 * f8) / f20)) * 50.0f;
        float f22 = (1.7f * fPow4) / ((0.007f * fPow4) + 1.0f);
        float fLog = ((float) Math.log((0.0228f * f21) + 1.0f)) * 43.85965f;
        double d2 = f19;
        float fCos = ((float) Math.cos(d2)) * fLog;
        float fSin = fLog * ((float) Math.sin(d2));
        fArr2[0] = fAtan2;
        fArr2[1] = fSqrt2;
        if (fArr != null) {
            fArr[0] = fPow4;
            fArr[1] = fSqrt;
            fArr[2] = f21;
            fArr[3] = fSqrt3;
            fArr[4] = f22;
            fArr[5] = fCos;
            fArr[6] = fSin;
        }
    }

    public static yi c(float f, float f2, float f3) {
        zd2 zd2Var = zd2.k;
        float f4 = zd2Var.d;
        double d = ((double) f) / 100.0d;
        Math.sqrt(d);
        float f5 = zd2Var.a + 4.0f;
        float f6 = zd2Var.i * f2;
        Math.sqrt(((f2 / ((float) Math.sqrt(d))) * zd2Var.d) / f5);
        float f7 = (1.7f * f) / ((0.007f * f) + 1.0f);
        float fLog = ((float) Math.log((((double) f6) * 0.0228d) + 1.0d)) * 43.85965f;
        double d2 = (3.1415927f * f3) / 180.0f;
        return new yi(f3, f2, f, f7, fLog * ((float) Math.cos(d2)), fLog * ((float) Math.sin(d2)));
    }

    public static int d(float f, float f2, float f3) {
        float f4;
        float f5;
        float f6;
        float f7;
        float f8;
        zd2 zd2Var = zd2.k;
        float f9 = f2;
        if (f9 < 1.0d || Math.round(f3) <= 0.0d || Math.round(f3) >= 100.0d) {
            return gw.k(f3);
        }
        float f10 = qf.HUE_RED;
        float fMin = f < qf.HUE_RED ? 0.0f : Math.min(360.0f, f);
        float f11 = 0.0f;
        boolean z = true;
        yi yiVar = null;
        float f12 = f9;
        while (Math.abs(f11 - f9) >= 0.4f) {
            float f13 = 100.0f;
            float f14 = 1000.0f;
            float f15 = f10;
            float f16 = 1000.0f;
            yi yiVar2 = null;
            while (true) {
                if (Math.abs(f15 - f13) <= 0.01f) {
                    f4 = fMin;
                    f5 = f9;
                    f10 = f10;
                    f6 = f12;
                    f7 = 2.0f;
                    break;
                }
                float f17 = ((f13 - f15) / 2.0f) + f15;
                f10 = f10;
                int iE = c(f17, f12, fMin).e(zd2.k);
                float fN = gw.n(iE);
                float fAbs = Math.abs(f3 - fN);
                if (fAbs < 0.2f) {
                    yi yiVarA = a(iE);
                    f7 = 2.0f;
                    f5 = f9;
                    yi yiVarC = c(yiVarA.c, yiVarA.b, fMin);
                    f4 = fMin;
                    float f18 = yiVarA.d - yiVarC.d;
                    float f19 = yiVarA.e - yiVarC.e;
                    float f20 = yiVarA.f - yiVarC.f;
                    double dSqrt = Math.sqrt((f20 * f20) + (f19 * f19) + (f18 * f18));
                    f8 = fN;
                    f6 = f12;
                    float fPow = (float) (Math.pow(dSqrt, 0.63d) * 1.41d);
                    if (fPow <= 1.0f) {
                        f16 = fPow;
                        yiVar2 = yiVarA;
                        f14 = fAbs;
                    }
                } else {
                    f4 = fMin;
                    f5 = f9;
                    f8 = fN;
                    f6 = f12;
                    f7 = 2.0f;
                }
                if (f14 == f10 && f16 == f10) {
                    break;
                }
                if (f8 < f3) {
                    f15 = f17;
                } else {
                    f13 = f17;
                }
                f12 = f6;
                f10 = f10;
                f9 = f5;
                fMin = f4;
            }
            if (!z) {
                if (yiVar2 == null) {
                    f9 = f6;
                } else {
                    f11 = f6;
                    yiVar = yiVar2;
                    f9 = f5;
                }
                f12 = ((f9 - f11) / f7) + f11;
            } else {
                if (yiVar2 != null) {
                    return yiVar2.e(zd2Var);
                }
                f12 = ((f5 - f11) / f7) + f11;
                z = false;
                f9 = f5;
            }
            fMin = f4;
        }
        return yiVar == null ? gw.k(f3) : yiVar.e(zd2Var);
    }

    /* JADX WARN: Code duplicated, block: B:8:0x001f  */
    public final int e(zd2 zd2Var) {
        float fSqrt;
        float f = this.b;
        double d = f;
        float f2 = this.c;
        if (d != 0.0d) {
            double d2 = f2;
            if (d2 == 0.0d) {
                fSqrt = qf.HUE_RED;
            } else {
                fSqrt = f / ((float) Math.sqrt(d2 / 100.0d));
            }
        } else {
            fSqrt = qf.HUE_RED;
        }
        float f3 = zd2Var.f;
        float f4 = zd2Var.h;
        float fPow = (float) Math.pow(((double) fSqrt) / Math.pow(1.64d - Math.pow(0.29d, f3), 0.73d), 1.1111111111111112d);
        double d3 = (this.a * 3.1415927f) / 180.0f;
        float fCos = ((float) (Math.cos(2.0d + d3) + 3.8d)) * 0.25f;
        float fPow2 = zd2Var.a * ((float) Math.pow(((double) f2) / 100.0d, (1.0d / ((double) zd2Var.d)) / ((double) zd2Var.j)));
        float f5 = fCos * 3846.1538f * zd2Var.e * zd2Var.c;
        float f6 = fPow2 / zd2Var.b;
        float fSin = (float) Math.sin(d3);
        float fCos2 = (float) Math.cos(d3);
        float f7 = (((0.305f + f6) * 23.0f) * fPow) / (((fPow * 108.0f) * fSin) + (((11.0f * fPow) * fCos2) + (f5 * 23.0f)));
        float f8 = fCos2 * f7;
        float f9 = f7 * fSin;
        float f10 = f6 * 460.0f;
        float f11 = ((288.0f * f9) + ((451.0f * f8) + f10)) / 1403.0f;
        float f12 = ((f10 - (891.0f * f8)) - (261.0f * f9)) / 1403.0f;
        float f13 = ((f10 - (f8 * 220.0f)) - (f9 * 6300.0f)) / 1403.0f;
        float f14 = 100.0f / f4;
        float fSignum = Math.signum(f11) * f14 * ((float) Math.pow((float) Math.max(0.0d, (((double) Math.abs(f11)) * 27.13d) / (400.0d - ((double) Math.abs(f11)))), 2.380952380952381d));
        float fSignum2 = Math.signum(f12) * f14 * ((float) Math.pow((float) Math.max(0.0d, (((double) Math.abs(f12)) * 27.13d) / (400.0d - ((double) Math.abs(f12)))), 2.380952380952381d));
        float fSignum3 = Math.signum(f13) * f14 * ((float) Math.pow((float) Math.max(0.0d, (((double) Math.abs(f13)) * 27.13d) / (400.0d - ((double) Math.abs(f13)))), 2.380952380952381d));
        float[] fArr = zd2Var.g;
        float f15 = fSignum / fArr[0];
        float f16 = fSignum2 / fArr[1];
        float f17 = fSignum3 / fArr[2];
        float[][] fArr2 = gw.b;
        float[] fArr3 = fArr2[0];
        float f18 = (fArr3[2] * f17) + (fArr3[1] * f16) + (fArr3[0] * f15);
        float[] fArr4 = fArr2[1];
        float f19 = (fArr4[2] * f17) + (fArr4[1] * f16) + (fArr4[0] * f15);
        float[] fArr5 = fArr2[2];
        return ColorUtils.XYZToColor(f18, f19, (f17 * fArr5[2]) + (f16 * fArr5[1]) + (f15 * fArr5[0]));
    }
}
