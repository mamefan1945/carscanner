package defpackage;

import android.animation.AnimatorSet;
import android.animation.ObjectAnimator;
import android.animation.ValueAnimator;
import android.content.res.Resources;
import android.graphics.Rect;
import android.os.Build;
import android.util.Log;
import android.util.Property;
import android.view.RoundedCorner;
import android.view.View;
import android.view.WindowInsets;
import androidx.activity.BackEventCompat;
import com.google.android.material.internal.ClippableRoundedCornerLayout;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class mx0 extends ew0 {
    public final float c;
    public final float d;
    public float e;
    public Rect f;
    public Rect g;
    public Integer h;

    public mx0(View view) {
        super(view);
        Resources resources = view.getResources();
        this.c = resources.getDimension(ag1.m3_back_progress_main_container_min_edge_gap);
        this.d = resources.getDimension(ag1.m3_back_progress_main_container_max_translation_y);
    }

    public final void b(View view) {
        if (a() == null) {
            return;
        }
        AnimatorSet animatorSetC = c(view);
        View view2 = this.view;
        if (view2 instanceof ClippableRoundedCornerLayout) {
            ClippableRoundedCornerLayout clippableRoundedCornerLayout = (ClippableRoundedCornerLayout) view2;
            ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(clippableRoundedCornerLayout.getCornerRadius(), d());
            valueAnimatorOfFloat.addUpdateListener(new b10(clippableRoundedCornerLayout, (byte) 3));
            animatorSetC.playTogether(valueAnimatorOfFloat);
        }
        animatorSetC.setDuration(this.cancelDuration);
        animatorSetC.start();
        this.e = qf.HUE_RED;
        this.f = null;
        this.g = null;
    }

    public final AnimatorSet c(View view) {
        AnimatorSet animatorSet = new AnimatorSet();
        animatorSet.playTogether(ObjectAnimator.ofFloat(this.view, (Property<View, Float>) View.SCALE_X, 1.0f), ObjectAnimator.ofFloat(this.view, (Property<View, Float>) View.SCALE_Y, 1.0f), ObjectAnimator.ofFloat(this.view, (Property<View, Float>) View.TRANSLATION_X, qf.HUE_RED), ObjectAnimator.ofFloat(this.view, (Property<View, Float>) View.TRANSLATION_Y, qf.HUE_RED));
        animatorSet.addListener(new kw0(view, (byte) 11));
        return animatorSet;
    }

    public final int d() {
        WindowInsets rootWindowInsets;
        Integer numValueOf = this.h;
        if (numValueOf == null) {
            int[] iArr = new int[2];
            this.view.getLocationOnScreen(iArr);
            int iMax = 0;
            if (iArr[1] == 0 && Build.VERSION.SDK_INT >= 31 && (rootWindowInsets = this.view.getRootWindowInsets()) != null) {
                RoundedCorner roundedCorner = rootWindowInsets.getRoundedCorner(0);
                int radius = roundedCorner != null ? roundedCorner.getRadius() : 0;
                RoundedCorner roundedCorner2 = rootWindowInsets.getRoundedCorner(1);
                int iMax2 = Math.max(radius, roundedCorner2 != null ? roundedCorner2.getRadius() : 0);
                RoundedCorner roundedCorner3 = rootWindowInsets.getRoundedCorner(3);
                int radius2 = roundedCorner3 != null ? roundedCorner3.getRadius() : 0;
                RoundedCorner roundedCorner4 = rootWindowInsets.getRoundedCorner(2);
                iMax = Math.max(iMax2, Math.max(radius2, roundedCorner4 != null ? roundedCorner4.getRadius() : 0));
            }
            numValueOf = Integer.valueOf(iMax);
            this.h = numValueOf;
        }
        return numValueOf.intValue();
    }

    public final void e(BackEventCompat backEventCompat, View view) {
        this.b = backEventCompat;
        float touchY = backEventCompat.getTouchY();
        View view2 = this.view;
        this.f = new Rect(view2.getLeft(), view2.getTop(), view2.getRight(), view2.getBottom());
        if (view != null) {
            this.g = vd2.a(this.view, view);
        }
        this.e = touchY;
    }

    public final void f(BackEventCompat backEventCompat, View view, float f) {
        if (this.b == null) {
            Log.w("MaterialBackHelper", "Must call startBackProgress() before updateBackProgress()");
        }
        BackEventCompat backEventCompat2 = this.b;
        this.b = backEventCompat;
        if (backEventCompat2 == null) {
            return;
        }
        if (view != null && view.getVisibility() != 4) {
            view.setVisibility(4);
        }
        boolean z = backEventCompat.getSwipeEdge() == 0;
        float progress = backEventCompat.getProgress();
        float touchY = backEventCompat.getTouchY();
        float interpolation = this.a.getInterpolation(progress);
        float width = this.view.getWidth();
        float height = this.view.getHeight();
        if (width <= qf.HUE_RED || height <= qf.HUE_RED) {
            return;
        }
        float fA = k7.a(1.0f, 0.9f, interpolation);
        float f2 = this.c;
        float fA2 = k7.a(qf.HUE_RED, Math.max(qf.HUE_RED, ((width - (0.9f * width)) / 2.0f) - f2), interpolation) * (z ? 1 : -1);
        float fMin = Math.min(Math.max(qf.HUE_RED, ((height - (fA * height)) / 2.0f) - f2), this.d);
        float f3 = touchY - this.e;
        float fA3 = k7.a(qf.HUE_RED, fMin, Math.abs(f3) / height) * Math.signum(f3);
        this.view.setScaleX(fA);
        this.view.setScaleY(fA);
        this.view.setTranslationX(fA2);
        this.view.setTranslationY(fA3);
        View view2 = this.view;
        if (view2 instanceof ClippableRoundedCornerLayout) {
            ClippableRoundedCornerLayout clippableRoundedCornerLayout = (ClippableRoundedCornerLayout) view2;
            clippableRoundedCornerLayout.a(clippableRoundedCornerLayout.getLeft(), clippableRoundedCornerLayout.getTop(), clippableRoundedCornerLayout.getRight(), clippableRoundedCornerLayout.getBottom(), k7.a(d(), f, interpolation));
        }
    }
}
