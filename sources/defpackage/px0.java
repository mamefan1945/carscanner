package defpackage;

import android.animation.AnimatorListenerAdapter;
import android.animation.AnimatorSet;
import android.animation.ObjectAnimator;
import android.animation.ValueAnimator;
import android.content.res.Resources;
import android.util.Property;
import android.view.Gravity;
import android.view.View;
import android.view.ViewGroup;
import androidx.activity.BackEventCompat;
import androidx.core.view.ViewCompat;
import androidx.interpolator.view.animation.FastOutSlowInInterpolator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class px0 extends ew0 {
    public final float c;
    public final float d;
    public final float e;

    public px0(View view) {
        super(view);
        Resources resources = view.getResources();
        this.c = resources.getDimension(ag1.m3_back_progress_side_container_max_scale_x_distance_shrink);
        this.d = resources.getDimension(ag1.m3_back_progress_side_container_max_scale_x_distance_grow);
        this.e = resources.getDimension(ag1.m3_back_progress_side_container_max_scale_y_distance);
    }

    public final void b() {
        if (a() == null) {
            return;
        }
        AnimatorSet animatorSet = new AnimatorSet();
        animatorSet.playTogether(ObjectAnimator.ofFloat(this.view, (Property<View, Float>) View.SCALE_X, 1.0f), ObjectAnimator.ofFloat(this.view, (Property<View, Float>) View.SCALE_Y, 1.0f));
        View view = this.view;
        if (view instanceof ViewGroup) {
            ViewGroup viewGroup = (ViewGroup) view;
            for (int i = 0; i < viewGroup.getChildCount(); i++) {
                animatorSet.playTogether(ObjectAnimator.ofFloat(viewGroup.getChildAt(i), (Property<View, Float>) View.SCALE_Y, 1.0f));
            }
        }
        animatorSet.setDuration(this.cancelDuration);
        animatorSet.start();
    }

    public final void c(BackEventCompat backEventCompat, int i, AnimatorListenerAdapter animatorListenerAdapter, ValueAnimator.AnimatorUpdateListener animatorUpdateListener) {
        int i2;
        boolean z = backEventCompat.getSwipeEdge() == 0;
        boolean z2 = (Gravity.getAbsoluteGravity(i, ViewCompat.getLayoutDirection(this.view)) & 3) == 3;
        float scaleX = this.view.getScaleX() * this.view.getWidth();
        ViewGroup.LayoutParams layoutParams = this.view.getLayoutParams();
        if (layoutParams instanceof ViewGroup.MarginLayoutParams) {
            ViewGroup.MarginLayoutParams marginLayoutParams = (ViewGroup.MarginLayoutParams) layoutParams;
            i2 = z2 ? marginLayoutParams.leftMargin : marginLayoutParams.rightMargin;
        } else {
            i2 = 0;
        }
        float f = scaleX + i2;
        View view = this.view;
        Property property = View.TRANSLATION_X;
        if (z2) {
            f = -f;
        }
        ObjectAnimator objectAnimatorOfFloat = ObjectAnimator.ofFloat(view, (Property<View, Float>) property, f);
        if (animatorUpdateListener != null) {
            objectAnimatorOfFloat.addUpdateListener(animatorUpdateListener);
        }
        objectAnimatorOfFloat.setInterpolator(new FastOutSlowInInterpolator());
        objectAnimatorOfFloat.setDuration(k7.c(backEventCompat.getProgress(), this.hideDurationMax, this.hideDurationMin));
        objectAnimatorOfFloat.addListener(new ox0(this, z, i));
        objectAnimatorOfFloat.addListener(animatorListenerAdapter);
        objectAnimatorOfFloat.start();
    }

    public final void d(int i, float f, boolean z) {
        float interpolation = this.a.getInterpolation(f);
        boolean z2 = (Gravity.getAbsoluteGravity(i, ViewCompat.getLayoutDirection(this.view)) & 3) == 3;
        boolean z3 = z == z2;
        int width = this.view.getWidth();
        int height = this.view.getHeight();
        float f2 = width;
        if (f2 > qf.HUE_RED) {
            float f3 = height;
            if (f3 <= qf.HUE_RED) {
                return;
            }
            float f4 = this.c / f2;
            float f5 = this.d / f2;
            float f6 = this.e / f3;
            View view = this.view;
            if (z2) {
                f2 = 0.0f;
            }
            view.setPivotX(f2);
            if (!z3) {
                f5 = -f4;
            }
            float fA = k7.a(qf.HUE_RED, f5, interpolation);
            float f7 = fA + 1.0f;
            this.view.setScaleX(f7);
            float fA2 = 1.0f - k7.a(qf.HUE_RED, f6, interpolation);
            this.view.setScaleY(fA2);
            View view2 = this.view;
            if (view2 instanceof ViewGroup) {
                ViewGroup viewGroup = (ViewGroup) view2;
                for (int i2 = 0; i2 < viewGroup.getChildCount(); i2++) {
                    View childAt = viewGroup.getChildAt(i2);
                    childAt.setPivotX(z2 ? childAt.getWidth() + (width - childAt.getRight()) : -childAt.getLeft());
                    childAt.setPivotY(-childAt.getTop());
                    float f8 = z3 ? 1.0f - fA : 1.0f;
                    float f9 = fA2 != qf.HUE_RED ? (f7 / fA2) * f8 : 1.0f;
                    childAt.setScaleX(f8);
                    childAt.setScaleY(f9);
                }
            }
        }
    }
}
