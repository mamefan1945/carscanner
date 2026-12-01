package defpackage;

import android.animation.ObjectAnimator;
import android.content.Context;
import android.view.animation.Interpolator;
import androidx.vectordrawable.graphics.drawable.Animatable2Compat;
import androidx.vectordrawable.graphics.drawable.AnimationUtilsCompat;
import com.google.android.material.progressindicator.b;
import com.google.android.material.progressindicator.c;
import com.google.android.material.progressindicator.e;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ds0 extends c {
    public static final int[] i = {533, 567, 850, 750};
    public static final int[] j = {1267, 1000, 333, 0};
    public static final b k = new b(Float.class, "animationFraction", 2);
    public ObjectAnimator a;
    public ObjectAnimator b;
    public final Interpolator[] c;
    public final gs0 d;
    public int e;
    public boolean f;
    public float g;
    public Animatable2Compat.AnimationCallback h;

    public ds0(Context context, gs0 gs0Var) {
        super(2);
        this.e = 0;
        this.h = null;
        this.d = gs0Var;
        this.c = new Interpolator[]{AnimationUtilsCompat.loadInterpolator(context, df1.linear_indeterminate_line1_head_interpolator), AnimationUtilsCompat.loadInterpolator(context, df1.linear_indeterminate_line1_tail_interpolator), AnimationUtilsCompat.loadInterpolator(context, df1.linear_indeterminate_line2_head_interpolator), AnimationUtilsCompat.loadInterpolator(context, df1.linear_indeterminate_line2_tail_interpolator)};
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
        Iterator<e10> it = this.activeIndicators.iterator();
        while (it.hasNext()) {
            it.next().c = this.d.indicatorColors[0];
        }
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
        a();
        if (this.drawable.isVisible()) {
            this.b.setFloatValues(this.g, 1.0f);
            this.b.setDuration((long) ((1.0f - this.g) * 1800.0f));
            this.b.start();
        }
    }

    @Override // com.google.android.material.progressindicator.c
    public final void f() {
        ObjectAnimator objectAnimator = this.a;
        b bVar = k;
        if (objectAnimator == null) {
            ObjectAnimator objectAnimatorOfFloat = ObjectAnimator.ofFloat(this, bVar, qf.HUE_RED, 1.0f);
            this.a = objectAnimatorOfFloat;
            objectAnimatorOfFloat.setDuration(1800L);
            this.a.setInterpolator(null);
            this.a.setRepeatCount(-1);
            this.a.addListener(new kw0(this, (byte) 10));
        }
        if (this.b == null) {
            ObjectAnimator objectAnimatorOfFloat2 = ObjectAnimator.ofFloat(this, bVar, 1.0f);
            this.b = objectAnimatorOfFloat2;
            objectAnimatorOfFloat2.setDuration(1800L);
            this.b.setInterpolator(null);
            this.b.addListener(new e(this));
        }
        this.e = 0;
        Iterator<e10> it = this.activeIndicators.iterator();
        while (it.hasNext()) {
            it.next().c = this.d.indicatorColors[0];
        }
        this.a.start();
    }

    @Override // com.google.android.material.progressindicator.c
    public final void g() {
        this.h = null;
    }
}
