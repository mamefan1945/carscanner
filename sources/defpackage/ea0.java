package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.animation.ValueAnimator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class ea0 extends AnimatorListenerAdapter implements ValueAnimator.AnimatorUpdateListener {
    public boolean a;
    public float b;
    public float c;
    public final /* synthetic */ ha0 d;

    public ea0(ha0 ha0Var) {
        this.d = ha0Var;
    }

    public float a() {
        return qf.HUE_RED;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        float f = (int) this.c;
        ga0 ga0Var = this.d.b;
        if (ga0Var != null) {
            ga0Var.setElevation(f);
        }
        this.a = false;
    }

    @Override // android.animation.ValueAnimator.AnimatorUpdateListener
    public final void onAnimationUpdate(ValueAnimator valueAnimator) {
        boolean z = this.a;
        ha0 ha0Var = this.d;
        if (!z) {
            ga0 ga0Var = ha0Var.b;
            this.b = ga0Var == null ? qf.HUE_RED : ga0Var.getElevation();
            this.c = a();
            this.a = true;
        }
        float f = this.b;
        float animatedFraction = (int) ((valueAnimator.getAnimatedFraction() * (this.c - f)) + f);
        ga0 ga0Var2 = ha0Var.b;
        if (ga0Var2 != null) {
            ga0Var2.setElevation(animatedFraction);
        }
    }
}
