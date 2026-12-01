package defpackage;

import android.animation.AnimatorSet;
import android.animation.ObjectAnimator;
import android.content.res.Resources;
import android.util.Property;
import android.view.View;
import android.view.ViewGroup;
import androidx.activity.BackEventCompat;
import androidx.interpolator.view.animation.FastOutSlowInInterpolator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class lw0 extends ew0 {
    public final float c;
    public final float d;

    public lw0(View view) {
        super(view);
        Resources resources = view.getResources();
        this.c = resources.getDimension(ag1.m3_back_progress_bottom_container_max_scale_x_distance);
        this.d = resources.getDimension(ag1.m3_back_progress_bottom_container_max_scale_y_distance);
    }

    public final void b() {
        if (a() == null) {
            return;
        }
        AnimatorSet animatorSetC = c();
        animatorSetC.setDuration(this.cancelDuration);
        animatorSetC.start();
    }

    public final AnimatorSet c() {
        AnimatorSet animatorSet = new AnimatorSet();
        animatorSet.playTogether(ObjectAnimator.ofFloat(this.view, (Property<View, Float>) View.SCALE_X, 1.0f), ObjectAnimator.ofFloat(this.view, (Property<View, Float>) View.SCALE_Y, 1.0f));
        View view = this.view;
        if (view instanceof ViewGroup) {
            ViewGroup viewGroup = (ViewGroup) view;
            for (int i = 0; i < viewGroup.getChildCount(); i++) {
                animatorSet.playTogether(ObjectAnimator.ofFloat(viewGroup.getChildAt(i), (Property<View, Float>) View.SCALE_Y, 1.0f));
            }
        }
        animatorSet.setInterpolator(new FastOutSlowInInterpolator());
        return animatorSet;
    }

    public final void d(BackEventCompat backEventCompat, kw0 kw0Var) {
        ObjectAnimator objectAnimatorOfFloat = ObjectAnimator.ofFloat(this.view, (Property<View, Float>) View.TRANSLATION_Y, this.view.getScaleY() * this.view.getHeight());
        objectAnimatorOfFloat.setInterpolator(new FastOutSlowInInterpolator());
        objectAnimatorOfFloat.setDuration(k7.c(backEventCompat.getProgress(), this.hideDurationMax, this.hideDurationMin));
        objectAnimatorOfFloat.addListener(new kw0(this, (byte) 0));
        objectAnimatorOfFloat.addListener(kw0Var);
        objectAnimatorOfFloat.start();
    }

    public final void e(BackEventCompat backEventCompat) {
        AnimatorSet animatorSetC = c();
        animatorSetC.setDuration(k7.c(backEventCompat.getProgress(), this.hideDurationMax, this.hideDurationMin));
        animatorSetC.start();
    }

    public final void f(float f) {
        float interpolation = this.a.getInterpolation(f);
        float width = this.view.getWidth();
        float height = this.view.getHeight();
        if (width <= qf.HUE_RED || height <= qf.HUE_RED) {
            return;
        }
        float f2 = this.c / width;
        float f3 = this.d / height;
        float fA = 1.0f - k7.a(qf.HUE_RED, f2, interpolation);
        float fA2 = 1.0f - k7.a(qf.HUE_RED, f3, interpolation);
        this.view.setScaleX(fA);
        this.view.setPivotY(height);
        this.view.setScaleY(fA2);
        View view = this.view;
        if (view instanceof ViewGroup) {
            ViewGroup viewGroup = (ViewGroup) view;
            for (int i = 0; i < viewGroup.getChildCount(); i++) {
                View childAt = viewGroup.getChildAt(i);
                childAt.setPivotY(-childAt.getTop());
                childAt.setScaleY(fA2 != qf.HUE_RED ? fA / fA2 : 1.0f);
            }
        }
    }
}
