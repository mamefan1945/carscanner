package defpackage;

import android.view.animation.AnimationUtils;
import androidx.dynamicanimation.animation.DynamicAnimation;
import androidx.dynamicanimation.animation.FloatValueHolder;
import androidx.dynamicanimation.animation.SpringAnimation;
import androidx.dynamicanimation.animation.SpringForce;
import androidx.transition.Transition;
import androidx.transition.TransitionListenerAdapter;
import androidx.transition.TransitionSeekController;
import androidx.transition.TransitionSet;
import androidx.transition.l;
import java.util.Arrays;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class x42 extends TransitionListenerAdapter implements TransitionSeekController, DynamicAnimation.OnAnimationUpdateListener {
    public boolean b;
    public boolean c;
    public SpringAnimation e;
    public final yp0 f;
    public Runnable g;
    public final /* synthetic */ TransitionSet h;
    public long a = -1;
    public byte d = 0;

    public x42(TransitionSet transitionSet) {
        this.h = transitionSet;
        yp0 yp0Var = new yp0();
        long[] jArr = new long[20];
        yp0Var.b = jArr;
        yp0Var.c = new float[20];
        yp0Var.a = 0;
        Arrays.fill(jArr, Long.MIN_VALUE);
        this.f = yp0Var;
    }

    @Override // androidx.transition.TransitionSeekController
    public final void a(long j) {
        if (this.e != null) {
            my1.k("setCurrentPlayTimeMillis() called after animation has been started");
            return;
        }
        long j2 = this.a;
        if (j == j2 || !this.b) {
            return;
        }
        if (!this.c) {
            TransitionSet transitionSet = this.h;
            if (j != 0 || j2 <= 0) {
                long j3 = transitionSet.I;
                if (j == j3 && j2 < j3) {
                    j = 1 + j3;
                }
            } else {
                j = -1;
            }
            if (j != j2) {
                transitionSet.o(j, j2);
                this.a = j;
            }
        }
        long jCurrentAnimationTimeMillis = AnimationUtils.currentAnimationTimeMillis();
        yp0 yp0Var = this.f;
        int i = (yp0Var.a + 1) % 20;
        yp0Var.a = i;
        ((long[]) yp0Var.b)[i] = jCurrentAnimationTimeMillis;
        ((float[]) yp0Var.c)[i] = j;
    }

    @Override // androidx.transition.TransitionSeekController
    public final void b() {
        if (this.b) {
            f();
            this.e.animateToFinalPosition(this.h.I + 1);
        } else {
            this.d = (byte) 1;
            this.g = null;
        }
    }

    @Override // androidx.transition.TransitionSeekController
    public final void c(Runnable runnable) {
        this.g = runnable;
        if (!this.b) {
            this.d = (byte) 2;
        } else {
            f();
            this.e.animateToFinalPosition(qf.HUE_RED);
        }
    }

    @Override // androidx.dynamicanimation.animation.DynamicAnimation.OnAnimationUpdateListener
    public final void d(float f) {
        TransitionSet transitionSet = this.h;
        long jMax = Math.max(-1L, Math.min(transitionSet.I + 1, Math.round(f)));
        transitionSet.o(jMax, this.a);
        this.a = jMax;
    }

    @Override // androidx.transition.TransitionSeekController
    public final long e() {
        return this.h.I;
    }

    public final void f() {
        if (this.e != null) {
            return;
        }
        long jCurrentAnimationTimeMillis = AnimationUtils.currentAnimationTimeMillis();
        float f = this.a;
        yp0 yp0Var = this.f;
        int i = yp0Var.a;
        float[] fArr = (float[]) yp0Var.c;
        long[] jArr = (long[]) yp0Var.b;
        char c = 20;
        int i2 = (i + 1) % 20;
        yp0Var.a = i2;
        jArr[i2] = jCurrentAnimationTimeMillis;
        fArr[i2] = f;
        this.e = new SpringAnimation(new FloatValueHolder());
        SpringForce springForce = new SpringForce();
        springForce.setDampingRatio(1.0f);
        springForce.setStiffness(200.0f);
        this.e.setSpring(springForce);
        this.e.setStartValue(this.a);
        this.e.addUpdateListener(this);
        SpringAnimation springAnimation = this.e;
        int i3 = yp0Var.a;
        long j = Long.MIN_VALUE;
        float fSqrt = qf.HUE_RED;
        if (i3 != 0 || jArr[i3] != Long.MIN_VALUE) {
            long j2 = jArr[i3];
            int i4 = 0;
            long j3 = j2;
            while (true) {
                long j4 = jArr[i3];
                if (j4 == j) {
                    break;
                }
                float f2 = j2 - j4;
                float fAbs = Math.abs(j4 - j3);
                if (f2 > 100.0f || fAbs > 40.0f) {
                    break;
                }
                if (i3 == 0) {
                    i3 = 20;
                }
                i3--;
                i4++;
                if (i4 >= 20) {
                    break;
                }
                j3 = j4;
                j = Long.MIN_VALUE;
            }
            if (i4 >= 2) {
                int i5 = yp0Var.a;
                float f3 = 1000.0f;
                if (i4 == 2) {
                    int i6 = i5 == 0 ? 19 : i5 - 1;
                    float f4 = jArr[i5] - jArr[i6];
                    if (f4 != qf.HUE_RED) {
                        fSqrt = ((fArr[i5] - fArr[i6]) / f4) * 1000.0f;
                    }
                } else {
                    int i7 = ((i5 - i4) + 21) % 20;
                    int i8 = (i5 + 21) % 20;
                    long j5 = jArr[i7];
                    float f5 = fArr[i7];
                    int i9 = i7 + 1;
                    int i10 = i9 % 20;
                    float f6 = 0.0f;
                    while (i10 != i8) {
                        long j6 = jArr[i10];
                        float f7 = fSqrt;
                        int i11 = i8;
                        float f8 = j6 - j5;
                        if (f8 != f7) {
                            float f9 = fArr[i10];
                            float f10 = (f9 - f5) / f8;
                            float fAbs2 = (Math.abs(f10) * (f10 - ((float) (Math.sqrt(2.0f * Math.abs(f6)) * ((double) Math.signum(f6)))))) + f6;
                            if (i10 == i9) {
                                fAbs2 *= 0.5f;
                            }
                            f6 = fAbs2;
                            f5 = f9;
                            j5 = j6;
                        }
                        i10 = (i10 + 1) % 20;
                        fSqrt = f7;
                        i8 = i11;
                        c = c;
                        f3 = f3;
                    }
                    fSqrt = ((float) (Math.sqrt(Math.abs(f6) * 2.0f) * ((double) Math.signum(f6)))) * f3;
                }
            }
        }
        springAnimation.setStartVelocity(fSqrt);
        this.e.setMaxValue(this.h.I + 1);
        this.e.setMinValue(-1.0f);
        this.e.setMinimumVisibleChange(4.0f);
        this.e.addEndListener(new DynamicAnimation.OnAnimationEndListener() { // from class: w42
            /* JADX WARN: Type inference fix 'apply assigned field type' failed
            java.lang.UnsupportedOperationException: ArgType.getObject(), call class: class jadx.core.dex.instructions.args.ArgType$UnknownArg
            	at jadx.core.dex.instructions.args.ArgType.getObject(ArgType.java:596)
            	at jadx.core.dex.attributes.nodes.ClassTypeVarsAttr.getTypeVarsMapFor(ClassTypeVarsAttr.java:35)
            	at jadx.core.dex.nodes.utils.TypeUtils.replaceClassGenerics(TypeUtils.java:177)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.insertExplicitUseCast(FixTypesVisitor.java:397)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.tryFieldTypeWithNewCasts(FixTypesVisitor.java:359)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.applyFieldType(FixTypesVisitor.java:309)
            	at jadx.core.dex.visitors.typeinference.FixTypesVisitor.visit(FixTypesVisitor.java:94)
             */
            @Override // androidx.dynamicanimation.animation.DynamicAnimation.OnAnimationEndListener
            public final void a(float f11, boolean z) {
                x42 x42Var = this.a;
                TransitionSet transitionSet = x42Var.h;
                if (z) {
                    return;
                }
                if (f11 >= 1.0f) {
                    transitionSet.l(transitionSet, l.ON_END, false);
                    return;
                }
                long j7 = transitionSet.I;
                Transition transitionAt = transitionSet.getTransitionAt(0);
                Transition transition = transitionAt.C;
                transitionAt.C = null;
                transitionSet.o(-1L, x42Var.a);
                transitionSet.o(j7, -1L);
                x42Var.a = j7;
                Runnable runnable = x42Var.g;
                if (runnable != null) {
                    runnable.run();
                }
                transitionSet.E.clear();
                if (transition != null) {
                    transition.l(transition, l.ON_END, true);
                }
            }
        });
    }

    @Override // androidx.transition.TransitionSeekController
    public final boolean isReady() {
        return this.b;
    }

    @Override // androidx.transition.TransitionListenerAdapter, androidx.transition.Transition.TransitionListener
    public final void onTransitionCancel(Transition transition) {
        this.c = true;
    }
}
