package androidx.constraintlayout.core.motion.utils;

import defpackage.b2;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class StopLogicEngine implements StopEngine {
    public float a;
    public float b;
    public float c;
    public float d;
    public float e;
    public float f;
    public float g;
    public float h;
    public float i;
    public byte j;
    public String k;
    public boolean l = false;
    public float m;
    public float n;
    public float o;

    public final void a(float f, float f2, float f3, float f4, float f5) {
        this.i = f2;
        if (f == qf.HUE_RED) {
            f = 1.0E-4f;
        }
        float f6 = f / f3;
        float f7 = (f6 * f) / 2.0f;
        if (f < qf.HUE_RED) {
            float fSqrt = (float) Math.sqrt((f2 - ((((-f) / f3) * f) / 2.0f)) * f3);
            if (fSqrt < f4) {
                this.k = "backward accelerate, decelerate";
                this.j = (byte) 2;
                this.a = f;
                this.b = fSqrt;
                this.c = qf.HUE_RED;
                float f8 = (fSqrt - f) / f3;
                this.d = f8;
                this.e = fSqrt / f3;
                this.g = ((f + fSqrt) * f8) / 2.0f;
                this.h = f2;
                this.i = f2;
                return;
            }
            this.k = "backward accelerate cruse decelerate";
            this.j = (byte) 3;
            this.a = f;
            this.b = f4;
            this.c = f4;
            float f9 = (f4 - f) / f3;
            this.d = f9;
            float f10 = f4 / f3;
            this.f = f10;
            float f11 = ((f + f4) * f9) / 2.0f;
            float f12 = (f10 * f4) / 2.0f;
            this.e = ((f2 - f11) - f12) / f4;
            this.g = f11;
            this.h = f2 - f12;
            this.i = f2;
            return;
        }
        if (f7 >= f2) {
            this.k = "hard stop";
            this.j = (byte) 1;
            this.a = f;
            this.b = qf.HUE_RED;
            this.g = f2;
            this.d = (2.0f * f2) / f;
            return;
        }
        float f13 = f2 - f7;
        float f14 = f13 / f;
        if (f14 + f6 < f5) {
            this.k = "cruse decelerate";
            this.j = (byte) 2;
            this.a = f;
            this.b = f;
            this.c = qf.HUE_RED;
            this.g = f13;
            this.h = f2;
            this.d = f14;
            this.e = f6;
            return;
        }
        float fSqrt2 = (float) Math.sqrt(((f * f) / 2.0f) + (f3 * f2));
        float f15 = (fSqrt2 - f) / f3;
        this.d = f15;
        float f16 = fSqrt2 / f3;
        this.e = f16;
        if (fSqrt2 < f4) {
            this.k = "accelerate decelerate";
            this.j = (byte) 2;
            this.a = f;
            this.b = fSqrt2;
            this.c = qf.HUE_RED;
            this.d = f15;
            this.e = f16;
            this.g = ((f + fSqrt2) * f15) / 2.0f;
            this.h = f2;
            return;
        }
        this.k = "accelerate cruse decelerate";
        this.j = (byte) 3;
        this.a = f;
        this.b = f4;
        this.c = f4;
        float f17 = (f4 - f) / f3;
        this.d = f17;
        float f18 = f4 / f3;
        this.f = f18;
        float f19 = ((f + f4) * f17) / 2.0f;
        float f20 = (f18 * f4) / 2.0f;
        this.e = ((f2 - f19) - f20) / f4;
        this.g = f19;
        this.h = f2 - f20;
        this.i = f2;
    }

    public void config(float f, float f2, float f3, float f4, float f5, float f6) {
        this.m = f;
        boolean z = f > f2;
        this.l = z;
        if (z) {
            a(-f3, f - f2, f5, f6, f4);
        } else {
            a(f3, f2 - f, f5, f6, f4);
        }
    }

    @Override // androidx.constraintlayout.core.motion.utils.StopEngine
    public String debug(String str, float f) {
        StringBuilder sb = new StringBuilder();
        sb.append(str);
        sb.append(" ===== ");
        StringBuilder sbU = b2.u(b2.s(sb, this.k, "\n"), str);
        sbU.append(this.l ? "backwards" : "forward ");
        sbU.append(" time = ");
        sbU.append(f);
        sbU.append("  stages ");
        StringBuilder sbV = b2.v(b2.r(sbU, "\n", this.j), str, " dur ");
        sbV.append(this.d);
        sbV.append(" vel ");
        sbV.append(this.a);
        sbV.append(" pos ");
        sbV.append(this.g);
        sbV.append("\n");
        String string = sbV.toString();
        if (this.j > 1) {
            StringBuilder sbV2 = b2.v(string, str, " dur ");
            sbV2.append(this.e);
            sbV2.append(" vel ");
            sbV2.append(this.b);
            sbV2.append(" pos ");
            sbV2.append(this.h);
            sbV2.append("\n");
            string = sbV2.toString();
        }
        if (this.j > 2) {
            StringBuilder sbV3 = b2.v(string, str, " dur ");
            sbV3.append(this.f);
            sbV3.append(" vel ");
            sbV3.append(this.c);
            sbV3.append(" pos ");
            sbV3.append(this.i);
            sbV3.append("\n");
            string = sbV3.toString();
        }
        float f2 = this.d;
        if (f <= f2) {
            return b2.q(string, str, "stage 0\n");
        }
        byte b = this.j;
        if (b == 1) {
            return b2.q(string, str, "end stage 0\n");
        }
        float f3 = f - f2;
        float f4 = this.e;
        if (f3 < f4) {
            return b2.q(string, str, " stage 1\n");
        }
        if (b == 2) {
            return b2.q(string, str, "end stage 1\n");
        }
        return f3 - f4 < this.f ? b2.q(string, str, " stage 2\n") : b2.q(string, str, " end stage 2\n");
    }

    @Override // androidx.constraintlayout.core.motion.utils.StopEngine
    public float getInterpolation(float f) {
        float f2;
        float f3 = this.d;
        if (f <= f3) {
            float f4 = this.a;
            f2 = ((((this.b - f4) * f) * f) / (f3 * 2.0f)) + (f4 * f);
        } else {
            byte b = this.j;
            if (b == 1) {
                f2 = this.g;
            } else {
                float f5 = f - f3;
                float f6 = this.e;
                if (f5 < f6) {
                    float f7 = this.g;
                    float f8 = this.b;
                    f2 = ((((this.c - f8) * f5) * f5) / (f6 * 2.0f)) + (f8 * f5) + f7;
                } else if (b == 2) {
                    f2 = this.h;
                } else {
                    float f9 = f5 - f6;
                    float f10 = this.f;
                    if (f9 <= f10) {
                        float f11 = this.h;
                        float f12 = this.c * f9;
                        f2 = (f11 + f12) - ((f12 * f9) / (f10 * 2.0f));
                    } else {
                        f2 = this.i;
                    }
                }
            }
        }
        this.n = f2;
        this.o = f;
        boolean z = this.l;
        float f13 = this.m;
        return z ? f13 - f2 : f13 + f2;
    }

    @Override // androidx.constraintlayout.core.motion.utils.StopEngine
    public float getVelocity(float f) {
        float f2 = this.d;
        if (f <= f2) {
            float f3 = this.a;
            return (((this.b - f3) * f) / f2) + f3;
        }
        byte b = this.j;
        if (b == 1) {
            return qf.HUE_RED;
        }
        float f4 = f - f2;
        float f5 = this.e;
        if (f4 < f5) {
            float f6 = this.b;
            return (((this.c - f6) * f4) / f5) + f6;
        }
        if (b == 2) {
            return qf.HUE_RED;
        }
        float f7 = f4 - f5;
        float f8 = this.f;
        if (f7 >= f8) {
            return qf.HUE_RED;
        }
        float f9 = this.c;
        return f9 - ((f7 * f9) / f8);
    }

    @Override // androidx.constraintlayout.core.motion.utils.StopEngine
    public boolean isStopped() {
        return getVelocity() < 1.0E-5f && Math.abs(this.i - this.n) < 1.0E-5f;
    }

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Decelerate implements StopEngine {
        public float a;
        public float b;
        public float c;
        public float d;
        public float e;
        public float f;
        public boolean g = false;

        public void config(float f, float f2, float f3) {
            this.g = false;
            this.a = f2;
            this.b = f3;
            this.f = f;
            float f4 = (f2 - f) / (f3 / 2.0f);
            this.e = f4;
            this.c = (-f3) / f4;
        }

        @Override // androidx.constraintlayout.core.motion.utils.StopEngine
        public String debug(String str, float f) {
            return this.e + " " + this.d;
        }

        @Override // androidx.constraintlayout.core.motion.utils.StopEngine
        public float getInterpolation(float f) {
            if (f > this.e) {
                this.g = true;
                return this.a;
            }
            getVelocity(f);
            return ((((this.c * f) / 2.0f) + this.b) * f) + this.f;
        }

        @Override // androidx.constraintlayout.core.motion.utils.StopEngine
        public float getVelocity(float f) {
            if (f > this.e) {
                return qf.HUE_RED;
            }
            float f2 = (this.c * f) + this.b;
            this.d = f2;
            return f2;
        }

        @Override // androidx.constraintlayout.core.motion.utils.StopEngine
        public boolean isStopped() {
            return this.g;
        }

        @Override // androidx.constraintlayout.core.motion.utils.StopEngine
        public float getVelocity() {
            return this.d;
        }
    }

    @Override // androidx.constraintlayout.core.motion.utils.StopEngine
    public float getVelocity() {
        boolean z = this.l;
        float velocity = getVelocity(this.o);
        return z ? -velocity : velocity;
    }
}
