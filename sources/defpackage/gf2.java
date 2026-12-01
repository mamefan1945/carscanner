package defpackage;

import android.view.animation.Interpolator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class gf2 {
    public final int a;
    public float b;
    public final Interpolator c;
    public final long d;
    public float e = 1.0f;

    public gf2(int i, Interpolator interpolator, long j) {
        this.a = i;
        this.c = interpolator;
        this.d = j;
    }

    public float a() {
        return this.e;
    }

    public long b() {
        return this.d;
    }

    public float c() {
        return this.b;
    }

    public float d() {
        float f = this.b;
        Interpolator interpolator = this.c;
        return interpolator != null ? interpolator.getInterpolation(f) : f;
    }

    public Interpolator e() {
        return this.c;
    }

    public int f() {
        return this.a;
    }

    public void g(float f) {
        this.e = f;
    }

    public void h(float f) {
        this.b = f;
    }
}
