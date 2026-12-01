package defpackage;

import android.animation.ObjectAnimator;
import androidx.interpolator.view.animation.FastOutSlowInInterpolator;
import androidx.vectordrawable.graphics.drawable.Animatable2Compat;
import com.google.android.material.progressindicator.a;
import com.google.android.material.progressindicator.b;
import com.google.android.material.progressindicator.c;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class um extends c {
    public static final int[] i = {0, 1350, 2700, 4050};
    public static final int[] j = {667, 2017, 3367, 4717};
    public static final int[] k = {1000, 2350, 3700, 5050};
    public static final b l;
    public static final wk m;
    public ObjectAnimator a;
    public ObjectAnimator b;
    public final FastOutSlowInInterpolator c;
    public final zm d;
    public int e;
    public float f;
    public float g;
    public Animatable2Compat.AnimationCallback h;

    static {
        Class<Float> cls = Float.class;
        l = new b(cls, "animationFraction", (byte) 0);
        m = new wk(cls, "completeEndFraction", (byte) 8);
    }

    public um(zm zmVar) {
        super(1);
        this.e = 0;
        this.h = null;
        this.d = zmVar;
        this.c = new FastOutSlowInInterpolator();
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
        this.e = 0;
        this.activeIndicators.get(0).c = this.d.indicatorColors[0];
        this.g = qf.HUE_RED;
    }

    @Override // com.google.android.material.progressindicator.c
    public final void d(Animatable2Compat.AnimationCallback animationCallback) {
        this.h = animationCallback;
    }

    @Override // com.google.android.material.progressindicator.c
    public final void e() {
        ObjectAnimator objectAnimator = this.b;
        if (objectAnimator == null || objectAnimator.isRunning()) {
            return;
        }
        if (this.drawable.isVisible()) {
            this.b.start();
        } else {
            a();
        }
    }

    @Override // com.google.android.material.progressindicator.c
    public final void f() {
        if (this.a == null) {
            ObjectAnimator objectAnimatorOfFloat = ObjectAnimator.ofFloat(this, l, qf.HUE_RED, 1.0f);
            this.a = objectAnimatorOfFloat;
            objectAnimatorOfFloat.setDuration(5400L);
            this.a.setInterpolator(null);
            this.a.setRepeatCount(-1);
            this.a.addListener(new kw0(this, (byte) 4));
        }
        if (this.b == null) {
            ObjectAnimator objectAnimatorOfFloat2 = ObjectAnimator.ofFloat(this, m, qf.HUE_RED, 1.0f);
            this.b = objectAnimatorOfFloat2;
            objectAnimatorOfFloat2.setDuration(333L);
            this.b.setInterpolator(this.c);
            this.b.addListener(new a(this));
        }
        this.e = 0;
        this.activeIndicators.get(0).c = this.d.indicatorColors[0];
        this.g = qf.HUE_RED;
        this.a.start();
    }

    @Override // com.google.android.material.progressindicator.c
    public final void g() {
        this.h = null;
    }
}
