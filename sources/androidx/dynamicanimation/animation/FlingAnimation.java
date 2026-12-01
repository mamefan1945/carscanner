package androidx.dynamicanimation.animation;

import defpackage.jj1;
import defpackage.qf;
import defpackage.t90;
import defpackage.y10;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class FlingAnimation extends DynamicAnimation<FlingAnimation> {
    public final t90 n;

    public FlingAnimation(FloatValueHolder floatValueHolder) {
        super(floatValueHolder);
        t90 t90Var = new t90();
        this.n = t90Var;
        t90Var.b = this.j * 0.75f * 62.5f;
    }

    @Override // androidx.dynamicanimation.animation.DynamicAnimation
    public final void c(float f) {
        this.n.b = f * 62.5f;
    }

    @Override // androidx.dynamicanimation.animation.DynamicAnimation
    public final boolean d(long j) {
        float f = this.b;
        float f2 = this.a;
        t90 t90Var = this.n;
        y10 y10Var = t90Var.c;
        float fExp = (float) (Math.exp((j / 1000.0f) * t90Var.a) * ((double) f2));
        y10Var.b = fExp;
        y10Var.a = ((fExp - f2) / t90Var.a) + f;
        if (Math.abs(fExp) < t90Var.b) {
            y10Var.b = qf.HUE_RED;
        }
        float f3 = y10Var.a;
        this.b = f3;
        float f4 = y10Var.b;
        this.a = f4;
        float f5 = this.h;
        if (f3 < f5) {
            this.b = f5;
            return true;
        }
        float f6 = this.g;
        if (f3 <= f6) {
            return f3 >= f6 || f3 <= f5 || Math.abs(f4) < t90Var.b;
        }
        this.b = f6;
        return true;
    }

    public float getFriction() {
        return this.n.a / (-4.2f);
    }

    public FlingAnimation setFriction(float f) {
        if (f > qf.HUE_RED) {
            this.n.a = f * (-4.2f);
            return this;
        }
        jj1.h("Friction must be positive");
        return null;
    }

    @Override // androidx.dynamicanimation.animation.DynamicAnimation
    public final DynamicAnimation setMaxValue(float f) {
        super.setMaxValue(f);
        return this;
    }

    @Override // androidx.dynamicanimation.animation.DynamicAnimation
    public final DynamicAnimation setMinValue(float f) {
        super.setMinValue(f);
        return this;
    }

    @Override // androidx.dynamicanimation.animation.DynamicAnimation
    public final DynamicAnimation setStartVelocity(float f) {
        super.setStartVelocity(f);
        return this;
    }

    public <K> FlingAnimation(K k, FloatPropertyCompat<K> floatPropertyCompat) {
        super(k, floatPropertyCompat);
        t90 t90Var = new t90();
        this.n = t90Var;
        t90Var.b = this.j * 0.75f * 62.5f;
    }
}
