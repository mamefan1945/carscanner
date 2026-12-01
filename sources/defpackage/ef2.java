package defpackage;

import android.animation.ValueAnimator;
import android.view.View;
import android.view.animation.PathInterpolator;
import androidx.core.graphics.Insets;
import androidx.core.view.WindowInsetsAnimationCompat;
import androidx.core.view.WindowInsetsCompat;
import androidx.core.view.g;
import java.util.Collections;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ef2 implements ValueAnimator.AnimatorUpdateListener {
    public final /* synthetic */ WindowInsetsAnimationCompat a;
    public final /* synthetic */ WindowInsetsCompat b;
    public final /* synthetic */ WindowInsetsCompat c;
    public final /* synthetic */ int d;
    public final /* synthetic */ View e;

    public ef2(WindowInsetsAnimationCompat windowInsetsAnimationCompat, WindowInsetsCompat windowInsetsCompat, WindowInsetsCompat windowInsetsCompat2, int i, View view) {
        this.a = windowInsetsAnimationCompat;
        this.b = windowInsetsCompat;
        this.c = windowInsetsCompat2;
        this.d = i;
        this.e = view;
    }

    @Override // android.animation.ValueAnimator.AnimatorUpdateListener
    public final void onAnimationUpdate(ValueAnimator valueAnimator) {
        float animatedFraction = valueAnimator.getAnimatedFraction();
        WindowInsetsAnimationCompat windowInsetsAnimationCompat = this.a;
        windowInsetsAnimationCompat.setFraction(animatedFraction);
        float interpolatedFraction = windowInsetsAnimationCompat.getInterpolatedFraction();
        PathInterpolator pathInterpolator = g.f;
        WindowInsetsCompat windowInsetsCompat = this.b;
        WindowInsetsCompat.Builder builder = new WindowInsetsCompat.Builder(windowInsetsCompat);
        for (int i = 1; i <= 512; i <<= 1) {
            if ((this.d & i) == 0) {
                builder.setInsets(i, windowInsetsCompat.getInsets(i));
            } else {
                Insets insets = windowInsetsCompat.getInsets(i);
                Insets insets2 = this.c.getInsets(i);
                float f = 1.0f - interpolatedFraction;
                builder.setInsets(i, WindowInsetsCompat.a(insets, (int) (((double) ((insets.left - insets2.left) * f)) + 0.5d), (int) (((double) ((insets.top - insets2.top) * f)) + 0.5d), (int) (((double) ((insets.right - insets2.right) * f)) + 0.5d), (int) (((double) ((insets.bottom - insets2.bottom) * f)) + 0.5d)));
            }
        }
        g.k(this.e, builder.build(), Collections.singletonList(windowInsetsAnimationCompat));
    }
}
