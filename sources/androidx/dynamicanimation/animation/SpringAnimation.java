package androidx.dynamicanimation.animation;

import android.util.AndroidRuntimeException;
import defpackage.gi0;
import defpackage.qf;
import defpackage.y10;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class SpringAnimation extends DynamicAnimation<SpringAnimation> {
    public SpringForce n;
    public float o;
    public boolean p;

    public SpringAnimation(FloatValueHolder floatValueHolder, float f) {
        super(floatValueHolder);
        this.n = null;
        this.o = Float.MAX_VALUE;
        this.p = false;
        this.n = new SpringForce(f);
    }

    public void animateToFinalPosition(float f) {
        if (isRunning()) {
            this.o = f;
            return;
        }
        SpringForce springForce = this.n;
        if (springForce == null) {
            springForce = new SpringForce(f);
            this.n = springForce;
        }
        springForce.setFinalPosition(f);
        start();
    }

    public boolean canSkipToEnd() {
        return this.n.b > 0.0d;
    }

    @Override // androidx.dynamicanimation.animation.DynamicAnimation
    public final void cancel() {
        super.cancel();
        float f = this.o;
        if (f != Float.MAX_VALUE) {
            SpringForce springForce = this.n;
            if (springForce == null) {
                this.n = new SpringForce(f);
            } else {
                springForce.setFinalPosition(f);
            }
            this.o = Float.MAX_VALUE;
        }
    }

    @Override // androidx.dynamicanimation.animation.DynamicAnimation
    public final boolean d(long j) {
        float f;
        boolean z = this.p;
        float f2 = this.o;
        if (z) {
            if (f2 != Float.MAX_VALUE) {
                this.n.setFinalPosition(f2);
                this.o = Float.MAX_VALUE;
            }
            this.b = this.n.getFinalPosition();
            this.a = qf.HUE_RED;
            this.p = false;
            return true;
        }
        SpringForce springForce = this.n;
        float f3 = this.b;
        if (f2 != Float.MAX_VALUE) {
            long j2 = j / 2;
            y10 y10VarA = springForce.a(f3, this.a, j2);
            this.n.setFinalPosition(this.o);
            this.o = Float.MAX_VALUE;
            y10 y10VarA2 = this.n.a(y10VarA.a, y10VarA.b, j2);
            f = y10VarA2.a;
            this.b = f;
            this.a = y10VarA2.b;
        } else {
            y10 y10VarA3 = springForce.a(f3, this.a, j);
            f = y10VarA3.a;
            this.b = f;
            this.a = y10VarA3.b;
        }
        float fMax = Math.max(f, this.h);
        this.b = fMax;
        float fMin = Math.min(fMax, this.g);
        this.b = fMin;
        if (!this.n.isAtEquilibrium(fMin, this.a)) {
            return false;
        }
        this.b = this.n.getFinalPosition();
        this.a = qf.HUE_RED;
        return true;
    }

    public SpringForce getSpring() {
        return this.n;
    }

    public SpringAnimation setSpring(SpringForce springForce) {
        this.n = springForce;
        return this;
    }

    public void skipToEnd() {
        if (!canSkipToEnd()) {
            gi0.i("Spring animations can only come to an end when there is damping");
        } else {
            if (!getAnimationHandler().e.m()) {
                throw new AndroidRuntimeException("Animations may only be started on the same thread as the animation handler");
            }
            if (this.f) {
                this.p = true;
            }
        }
    }

    @Override // androidx.dynamicanimation.animation.DynamicAnimation
    public final void start() {
        SpringForce springForce = this.n;
        if (springForce == null) {
            gi0.i("Incomplete SpringAnimation: Either final position or a spring force needs to be set.");
            return;
        }
        double finalPosition = springForce.getFinalPosition();
        if (finalPosition > this.g) {
            gi0.i("Final position of the spring cannot be greater than the max value.");
            return;
        }
        if (finalPosition < this.h) {
            gi0.i("Final position of the spring cannot be less than the min value.");
            return;
        }
        SpringForce springForce2 = this.n;
        double d = this.j * 0.75f;
        springForce2.getClass();
        double dAbs = Math.abs(d);
        springForce2.d = dAbs;
        springForce2.e = dAbs * 62.5d;
        super.start();
    }

    public SpringAnimation(FloatValueHolder floatValueHolder) {
        super(floatValueHolder);
        this.n = null;
        this.o = Float.MAX_VALUE;
        this.p = false;
    }

    @Override // androidx.dynamicanimation.animation.DynamicAnimation
    public final void c(float f) {
    }

    public <K> SpringAnimation(K k, FloatPropertyCompat<K> floatPropertyCompat) {
        super(k, floatPropertyCompat);
        this.n = null;
        this.o = Float.MAX_VALUE;
        this.p = false;
    }

    public <K> SpringAnimation(K k, FloatPropertyCompat<K> floatPropertyCompat, float f) {
        super(k, floatPropertyCompat);
        this.n = null;
        this.o = Float.MAX_VALUE;
        this.p = false;
        this.n = new SpringForce(f);
    }
}
