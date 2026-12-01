package androidx.constraintlayout.core.motion.utils;

import androidx.constraintlayout.core.motion.MotionWidget;
import defpackage.b2;
import defpackage.jn2;
import defpackage.u6;
import defpackage.up0;
import java.lang.reflect.Array;
import java.text.DecimalFormat;
import java.util.ArrayList;
import java.util.Collections;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class KeyCycleOscillator {
    public CurveFit a;
    public jn2 b;
    public String c;
    public int d = 0;
    public String e = null;
    public int mVariesBy = 0;
    public final ArrayList f = new ArrayList();

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class PathRotateSet extends KeyCycleOscillator {
        public final int g;

        public PathRotateSet(String str) {
            this.g = b2.f(str);
        }

        public void setPathRotate(MotionWidget motionWidget, float f, double d, double d2) {
            motionWidget.setRotationZ(get(f) + ((float) Math.toDegrees(Math.atan2(d2, d))));
        }

        @Override // androidx.constraintlayout.core.motion.utils.KeyCycleOscillator
        public final void setProperty(MotionWidget motionWidget, float f) {
            motionWidget.setValue(this.g, get(f));
        }
    }

    public static KeyCycleOscillator makeWidgetCycle(String str) {
        if (str.equals("pathRotate")) {
            return new PathRotateSet(str);
        }
        a aVar = new a();
        aVar.g = b2.f(str);
        return aVar;
    }

    public float get(float f) {
        jn2 jn2Var = this.b;
        CurveFit curveFit = (CurveFit) jn2Var.h;
        double[] dArr = (double[]) jn2Var.i;
        if (curveFit != null) {
            curveFit.getPos(f, dArr);
        } else {
            dArr[0] = ((float[]) jn2Var.f)[0];
            dArr[1] = ((float[]) jn2Var.g)[0];
            dArr[2] = ((float[]) jn2Var.c)[0];
        }
        double[] dArr2 = (double[]) jn2Var.i;
        return (float) ((((Oscillator) jn2Var.b).getValue(f, dArr2[1]) * ((double[]) jn2Var.i)[2]) + dArr2[0]);
    }

    public CurveFit getCurveFit() {
        return this.a;
    }

    public float getSlope(float f) {
        jn2 jn2Var = this.b;
        CurveFit curveFit = (CurveFit) jn2Var.h;
        double[] dArr = (double[]) jn2Var.j;
        if (curveFit != null) {
            double d = f;
            curveFit.getSlope(d, dArr);
            ((CurveFit) jn2Var.h).getPos(d, (double[]) jn2Var.i);
        } else {
            dArr[0] = 0.0d;
            dArr[1] = 0.0d;
            dArr[2] = 0.0d;
        }
        double d2 = f;
        double value = ((Oscillator) jn2Var.b).getValue(d2, ((double[]) jn2Var.i)[1]);
        double slope = ((Oscillator) jn2Var.b).getSlope(d2, ((double[]) jn2Var.i)[1], ((double[]) jn2Var.j)[1]);
        double[] dArr2 = (double[]) jn2Var.j;
        return (float) ((slope * ((double[]) jn2Var.i)[2]) + (value * dArr2[2]) + dArr2[0]);
    }

    public void setPoint(int i, int i2, String str, int i3, float f, float f2, float f3, float f4, Object obj) {
        this.f.add(new up0(i, f, f2, f3, f4));
        if (i3 != -1) {
            this.mVariesBy = i3;
        }
        this.d = i2;
        setCustom(obj);
        this.e = str;
    }

    public void setType(String str) {
        this.c = str;
    }

    public void setup(float f) {
        int i;
        ArrayList arrayList = this.f;
        int size = arrayList.size();
        if (size == 0) {
            return;
        }
        byte b = 3;
        Collections.sort(arrayList, new u6(b));
        double[] dArr = new double[size];
        int i2 = 2;
        int i3 = 1;
        int i4 = 0;
        Class cls = Double.TYPE;
        double[][] dArr2 = (double[][]) Array.newInstance((Class<?>) cls, size, 3);
        int i5 = this.d;
        String str = this.e;
        jn2 jn2Var = new jn2();
        Oscillator oscillator = new Oscillator();
        jn2Var.b = oscillator;
        oscillator.setType(i5, str);
        jn2Var.c = new float[size];
        jn2Var.d = new double[size];
        jn2Var.e = new float[size];
        jn2Var.f = new float[size];
        jn2Var.g = new float[size];
        float[] fArr = new float[size];
        this.b = jn2Var;
        int i6 = 0;
        int i7 = 0;
        for (int size2 = arrayList.size(); i7 < size2; size2 = size2) {
            Object obj = arrayList.get(i7);
            i7++;
            up0 up0Var = (up0) obj;
            float f2 = up0Var.d;
            dArr[i6] = ((double) f2) * 0.01d;
            double[] dArr3 = dArr2[i6];
            float f3 = up0Var.b;
            int i8 = i3;
            int i9 = i4;
            dArr3[i9] = f3;
            float f4 = up0Var.c;
            byte b2 = b;
            int i10 = i2;
            dArr3[i8] = f4;
            float f5 = up0Var.e;
            dArr3[i10] = f5;
            jn2 jn2Var2 = this.b;
            ((double[]) jn2Var2.d)[i6] = ((double) up0Var.a) / 100.0d;
            ((float[]) jn2Var2.e)[i6] = f2;
            ((float[]) jn2Var2.f)[i6] = f4;
            ((float[]) jn2Var2.g)[i6] = f5;
            ((float[]) jn2Var2.c)[i6] = f3;
            i6++;
            i3 = i8;
            cls = cls;
            arrayList = arrayList;
            i4 = i9;
            i2 = i10;
            b = b2;
        }
        byte b3 = b;
        int i11 = i2;
        int i12 = i3;
        int i13 = i4;
        jn2 jn2Var3 = this.b;
        float[] fArr2 = (float[]) jn2Var3.e;
        Oscillator oscillator2 = (Oscillator) jn2Var3.b;
        double[] dArr4 = (double[]) jn2Var3.d;
        int length = dArr4.length;
        int[] iArr = new int[i11];
        iArr[i12] = b3;
        iArr[i13] = length;
        double[][] dArr5 = (double[][]) Array.newInstance((Class<?>) cls, iArr);
        float[] fArr3 = (float[]) jn2Var3.c;
        jn2Var3.i = new double[fArr3.length + i11];
        jn2Var3.j = new double[fArr3.length + i11];
        if (dArr4[i13] > 0.0d) {
            oscillator2.addPoint(0.0d, fArr2[i13]);
        }
        int length2 = dArr4.length - 1;
        if (dArr4[length2] < 1.0d) {
            oscillator2.addPoint(1.0d, fArr2[length2]);
        }
        for (int i14 = i13; i14 < dArr5.length; i14++) {
            double[] dArr6 = dArr5[i14];
            dArr6[i13] = ((float[]) jn2Var3.f)[i14];
            dArr6[i12] = ((float[]) jn2Var3.g)[i14];
            dArr6[2] = fArr3[i14];
            oscillator2.addPoint(dArr4[i14], fArr2[i14]);
        }
        oscillator2.normalize();
        if (dArr4.length > i12) {
            i = i13;
            jn2Var3.h = CurveFit.get(i, dArr4, dArr5);
        } else {
            i = i13;
            jn2Var3.h = null;
        }
        this.a = CurveFit.get(i, dArr, dArr2);
    }

    public final String toString() {
        String str = this.c;
        DecimalFormat decimalFormat = new DecimalFormat("##.##");
        ArrayList arrayList = this.f;
        int size = arrayList.size();
        int i = 0;
        while (i < size) {
            Object obj = arrayList.get(i);
            i++;
            up0 up0Var = (up0) obj;
            str = str + "[" + up0Var.a + " , " + decimalFormat.format(up0Var.b) + "] ";
        }
        return str;
    }

    public boolean variesByPath() {
        return this.mVariesBy == 1;
    }

    public void setCustom(Object obj) {
    }

    public void setPoint(int i, int i2, String str, int i3, float f, float f2, float f3, float f4) {
        this.f.add(new up0(i, f, f2, f3, f4));
        if (i3 != -1) {
            this.mVariesBy = i3;
        }
        this.d = i2;
        this.e = str;
    }

    public void setProperty(MotionWidget motionWidget, float f) {
    }
}
