package androidx.constraintlayout.core.motion.utils;

import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class Oscillator {
    public static final int BOUNCE = 6;
    public static final int COS_WAVE = 5;
    public static final int CUSTOM = 7;
    public static final int REVERSE_SAW_WAVE = 4;
    public static final int SAW_WAVE = 3;
    public static final int SIN_WAVE = 0;
    public static final int SQUARE_WAVE = 1;
    public static String TAG = "Oscillator";
    public static final int TRIANGLE_WAVE = 2;
    public float[] a = new float[0];
    public double[] b = new double[0];
    public double[] c;
    public MonotonicCurveFit d;
    public int e;

    public final double a(double d) {
        if (d <= 0.0d) {
            return 0.0d;
        }
        if (d >= 1.0d) {
            return 1.0d;
        }
        int iBinarySearch = Arrays.binarySearch(this.b, d);
        if (iBinarySearch < 0) {
            iBinarySearch = (-iBinarySearch) - 1;
        }
        float[] fArr = this.a;
        float f = fArr[iBinarySearch];
        int i = iBinarySearch - 1;
        float f2 = fArr[i];
        double d2 = f - f2;
        double[] dArr = this.b;
        double d3 = dArr[iBinarySearch];
        double d4 = dArr[i];
        double d5 = d2 / (d3 - d4);
        return ((((d * d) - (d4 * d4)) * d5) / 2.0d) + ((d - d4) * (((double) f2) - (d5 * d4))) + this.c[i];
    }

    public void addPoint(double d, float f) {
        int length = this.a.length + 1;
        int iBinarySearch = Arrays.binarySearch(this.b, d);
        if (iBinarySearch < 0) {
            iBinarySearch = (-iBinarySearch) - 1;
        }
        this.b = Arrays.copyOf(this.b, length);
        this.a = Arrays.copyOf(this.a, length);
        this.c = new double[length];
        double[] dArr = this.b;
        System.arraycopy(dArr, iBinarySearch, dArr, iBinarySearch + 1, (length - iBinarySearch) - 1);
        this.b[iBinarySearch] = d;
        this.a[iBinarySearch] = f;
    }

    public double getSlope(double d, double d2, double d3) {
        double d4;
        double dA = a(d) + d2;
        if (d <= 0.0d) {
            d4 = 0.0d;
        } else if (d >= 1.0d) {
            d4 = 1.0d;
        } else {
            int iBinarySearch = Arrays.binarySearch(this.b, d);
            if (iBinarySearch < 0) {
                iBinarySearch = (-iBinarySearch) - 1;
            }
            float[] fArr = this.a;
            float f = fArr[iBinarySearch];
            int i = iBinarySearch - 1;
            float f2 = fArr[i];
            double d5 = f - f2;
            double[] dArr = this.b;
            double d6 = dArr[iBinarySearch];
            double d7 = dArr[i];
            double d8 = d5 / (d6 - d7);
            d4 = (((double) f2) - (d8 * d7)) + (d * d8);
        }
        double d9 = d4 + d3;
        switch (this.e) {
            case 1:
                return 0.0d;
            case 2:
                return Math.signum((((dA * 4.0d) + 3.0d) % 4.0d) - 2.0d) * d9 * 4.0d;
            case 3:
                return d9 * 2.0d;
            case 4:
                return (-d9) * 2.0d;
            case 5:
                return Math.sin(6.283185307179586d * dA) * (-6.283185307179586d) * d9;
            case 6:
                return ((((dA * 4.0d) + 2.0d) % 4.0d) - 2.0d) * d9 * 4.0d;
            case 7:
                return this.d.getSlope(dA % 1.0d, 0);
            default:
                return Math.cos(6.283185307179586d * dA) * d9 * 6.283185307179586d;
        }
    }

    public double getValue(double d, double d2) {
        double dA = a(d) + d2;
        switch (this.e) {
            case 1:
                return Math.signum(0.5d - (dA % 1.0d));
            case 2:
                return 1.0d - Math.abs((((dA * 4.0d) + 1.0d) % 4.0d) - 2.0d);
            case 3:
                return (((dA * 2.0d) + 1.0d) % 2.0d) - 1.0d;
            case 4:
                return 1.0d - (((dA * 2.0d) + 1.0d) % 2.0d);
            case 5:
                return Math.cos((d2 + dA) * 6.283185307179586d);
            case 6:
                double dAbs = 1.0d - Math.abs(((dA * 4.0d) % 4.0d) - 2.0d);
                return 1.0d - (dAbs * dAbs);
            case 7:
                return this.d.getPos(dA % 1.0d, 0);
            default:
                return Math.sin(6.283185307179586d * dA);
        }
    }

    public void normalize() {
        double d = 0.0d;
        int i = 0;
        while (true) {
            float[] fArr = this.a;
            if (i >= fArr.length) {
                break;
            }
            d += (double) fArr[i];
            i++;
        }
        int i2 = 1;
        double d2 = 0.0d;
        int i3 = 1;
        while (true) {
            float[] fArr2 = this.a;
            if (i3 >= fArr2.length) {
                break;
            }
            int i4 = i3 - 1;
            float f = (fArr2[i4] + fArr2[i3]) / 2.0f;
            double[] dArr = this.b;
            d2 += (dArr[i3] - dArr[i4]) * ((double) f);
            i3++;
        }
        int i5 = 0;
        while (true) {
            float[] fArr3 = this.a;
            if (i5 >= fArr3.length) {
                break;
            }
            fArr3[i5] = fArr3[i5] * ((float) (d / d2));
            i5++;
        }
        this.c[0] = 0.0d;
        while (true) {
            float[] fArr4 = this.a;
            if (i2 >= fArr4.length) {
                return;
            }
            int i6 = i2 - 1;
            float f2 = (fArr4[i6] + fArr4[i2]) / 2.0f;
            double[] dArr2 = this.b;
            double d3 = dArr2[i2] - dArr2[i6];
            double[] dArr3 = this.c;
            dArr3[i2] = (d3 * ((double) f2)) + dArr3[i6];
            i2++;
        }
    }

    public void setType(int i, String str) {
        this.e = i;
        if (str != null) {
            this.d = MonotonicCurveFit.buildWave(str);
        }
    }

    public final String toString() {
        return "pos =" + Arrays.toString(this.b) + " period=" + Arrays.toString(this.a);
    }
}
