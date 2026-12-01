package androidx.constraintlayout.core.motion.utils;

import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class SpringStopEngine implements StopEngine {
    public double b;
    public double c;
    public float d;
    public float e;
    public float f;
    public float g;
    public float h;
    public double a = 0.5d;
    public int i = 0;

    @Override // androidx.constraintlayout.core.motion.utils.StopEngine
    public String debug(String str, float f) {
        return null;
    }

    public float getAcceleration() {
        double d = this.b;
        return ((float) (((-d) * (((double) this.e) - this.c)) - (this.a * ((double) this.f)))) / this.g;
    }

    @Override // androidx.constraintlayout.core.motion.utils.StopEngine
    public float getInterpolation(float f) {
        double d = f - this.d;
        if (d > 0.0d) {
            double d2 = this.b;
            double d3 = this.a;
            int iSqrt = (int) ((9.0d / ((Math.sqrt(d2 / ((double) this.g)) * d) * 4.0d)) + 1.0d);
            double d4 = d / ((double) iSqrt);
            int i = 0;
            while (i < iSqrt) {
                float f2 = this.e;
                double d5 = f2;
                double d6 = this.c;
                double d7 = d4;
                float f3 = this.f;
                double d8 = f3;
                double d9 = ((-d2) * (d5 - d6)) - (d3 * d8);
                double d10 = this.g;
                double d11 = (((d9 / d10) * d7) / 2.0d) + d8;
                double d12 = ((((-((((d7 * d11) / 2.0d) + d5) - d6)) * d2) - (d11 * d3)) / d10) * d7;
                float f4 = f3 + ((float) d12);
                this.f = f4;
                float f5 = f2 + ((float) (((d12 / 2.0d) + d8) * d7));
                this.e = f5;
                int i2 = this.i;
                if (i2 > 0) {
                    if (f5 < qf.HUE_RED && (i2 & 1) == 1) {
                        f5 = -f5;
                        this.e = f5;
                        f4 = -f4;
                        this.f = f4;
                    }
                    if (f5 > 1.0f && (i2 & 2) == 2) {
                        this.e = 2.0f - f5;
                        this.f = -f4;
                    }
                }
                i++;
                d4 = d7;
            }
        }
        this.d = f;
        if (isStopped()) {
            this.e = (float) this.c;
        }
        return this.e;
    }

    @Override // androidx.constraintlayout.core.motion.utils.StopEngine
    public float getVelocity(float f) {
        return this.f;
    }

    @Override // androidx.constraintlayout.core.motion.utils.StopEngine
    public boolean isStopped() {
        double d = ((double) this.e) - this.c;
        double d2 = this.b;
        double d3 = this.f;
        return Math.sqrt((((d2 * d) * d) + ((d3 * d3) * ((double) this.g))) / d2) <= ((double) this.h);
    }

    public void springConfig(float f, float f2, float f3, float f4, float f5, float f6, float f7, int i) {
        this.c = f2;
        this.a = f6;
        this.e = f;
        this.b = f5;
        this.g = f4;
        this.h = f7;
        this.i = i;
        this.d = qf.HUE_RED;
    }

    @Override // androidx.constraintlayout.core.motion.utils.StopEngine
    public float getVelocity() {
        return qf.HUE_RED;
    }
}
