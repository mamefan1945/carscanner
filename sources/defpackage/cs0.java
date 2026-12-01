package defpackage;

import android.animation.ObjectAnimator;
import androidx.interpolator.view.animation.FastOutSlowInInterpolator;
import com.google.android.material.progressindicator.b;
import com.google.android.material.progressindicator.c;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cs0 extends c {
    public static final b g = new b(Float.class, "animationFraction", (byte) 1);
    public ObjectAnimator a;
    public final FastOutSlowInInterpolator b;
    public final gs0 c;
    public int d;
    public boolean e;
    public float f;

    public cs0(gs0 gs0Var) {
        super(3);
        this.d = 1;
        this.c = gs0Var;
        this.b = new FastOutSlowInInterpolator();
    }

    @Override // com.google.android.material.progressindicator.c
    public final void a() {
        ObjectAnimator objectAnimator = this.a;
        if (objectAnimator != null) {
            objectAnimator.cancel();
        }
    }

    @Override // com.google.android.material.progressindicator.c
    public final void c() {
        h();
    }

    @Override // com.google.android.material.progressindicator.c
    public final void f() {
        if (this.a == null) {
            ObjectAnimator objectAnimatorOfFloat = ObjectAnimator.ofFloat(this, g, qf.HUE_RED, 1.0f);
            this.a = objectAnimatorOfFloat;
            objectAnimatorOfFloat.setDuration(333L);
            this.a.setInterpolator(null);
            this.a.setRepeatCount(-1);
            this.a.addListener(new kw0(this, (byte) 9));
        }
        h();
        this.a.start();
    }

    public final void h() {
        this.e = true;
        this.d = 1;
        for (e10 e10Var : this.activeIndicators) {
            gs0 gs0Var = this.c;
            e10Var.c = gs0Var.indicatorColors[0];
            e10Var.d = gs0Var.indicatorTrackGapSize / 2;
        }
    }
}
