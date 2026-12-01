package androidx.core.view;

import android.animation.ValueAnimator;
import android.view.View;
import android.view.WindowInsets;
import android.view.animation.Interpolator;
import androidx.core.graphics.Insets;
import defpackage.c10;
import defpackage.ef2;
import defpackage.j91;
import defpackage.qf;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class f implements View.OnApplyWindowInsetsListener {
    public final WindowInsetsAnimationCompat.Callback a;
    public WindowInsetsCompat b;

    public f(View view, WindowInsetsAnimationCompat.Callback callback) {
        this.a = callback;
        WindowInsetsCompat rootWindowInsets = ViewCompat.getRootWindowInsets(view);
        this.b = rootWindowInsets != null ? new WindowInsetsCompat.Builder(rootWindowInsets).build() : null;
    }

    @Override // android.view.View.OnApplyWindowInsetsListener
    public final WindowInsets onApplyWindowInsets(View view, WindowInsets windowInsets) {
        Interpolator interpolator;
        if (!view.isLaidOut()) {
            this.b = WindowInsetsCompat.toWindowInsetsCompat(windowInsets, view);
            return g.m(view, windowInsets);
        }
        WindowInsetsCompat windowInsetsCompat = WindowInsetsCompat.toWindowInsetsCompat(windowInsets, view);
        WindowInsetsCompat rootWindowInsets = this.b;
        if (rootWindowInsets == null) {
            rootWindowInsets = ViewCompat.getRootWindowInsets(view);
            this.b = rootWindowInsets;
        }
        if (rootWindowInsets == null) {
            this.b = windowInsetsCompat;
            return g.m(view, windowInsets);
        }
        WindowInsetsAnimationCompat.Callback callbackN = g.n(view);
        if (callbackN != null && Objects.equals(callbackN.mDispachedInsets, windowInsetsCompat)) {
            return g.m(view, windowInsets);
        }
        int[] iArr = new int[1];
        int[] iArr2 = new int[1];
        WindowInsetsCompat windowInsetsCompat2 = this.b;
        for (int i = 1; i <= 512; i <<= 1) {
            Insets insets = windowInsetsCompat.getInsets(i);
            Insets insets2 = windowInsetsCompat2.getInsets(i);
            int i2 = insets.left;
            int i3 = insets2.left;
            boolean z = i2 > i3 || insets.top > insets2.top || insets.right > insets2.right || insets.bottom > insets2.bottom;
            if (z != (i2 < i3 || insets.top < insets2.top || insets.right < insets2.right || insets.bottom < insets2.bottom)) {
                if (z) {
                    iArr[0] = iArr[0] | i;
                } else {
                    iArr2[0] = iArr2[0] | i;
                }
            }
        }
        int i4 = iArr[0];
        int i5 = iArr2[0];
        int i6 = i4 | i5;
        if (i6 == 0) {
            this.b = windowInsetsCompat;
            return g.m(view, windowInsets);
        }
        WindowInsetsCompat windowInsetsCompat3 = this.b;
        if ((WindowInsetsCompat.Type.ime() & i4) != 0) {
            interpolator = g.f;
        } else if ((WindowInsetsCompat.Type.ime() & i5) != 0) {
            interpolator = g.g;
        } else if ((i4 & WindowInsetsCompat.Type.systemBars()) != 0) {
            interpolator = g.h;
        } else {
            interpolator = (WindowInsetsCompat.Type.systemBars() & i5) != 0 ? g.i : null;
        }
        WindowInsetsAnimationCompat windowInsetsAnimationCompat = new WindowInsetsAnimationCompat(i6, interpolator, (WindowInsetsCompat.Type.ime() & i6) != 0 ? 160L : 250L);
        windowInsetsAnimationCompat.setFraction(qf.HUE_RED);
        ValueAnimator duration = ValueAnimator.ofFloat(qf.HUE_RED, 1.0f).setDuration(windowInsetsAnimationCompat.getDurationMillis());
        Insets insets3 = windowInsetsCompat.getInsets(i6);
        Insets insets4 = windowInsetsCompat3.getInsets(i6);
        WindowInsetsAnimationCompat.BoundsCompat boundsCompat = new WindowInsetsAnimationCompat.BoundsCompat(Insets.of(Math.min(insets3.left, insets4.left), Math.min(insets3.top, insets4.top), Math.min(insets3.right, insets4.right), Math.min(insets3.bottom, insets4.bottom)), Insets.of(Math.max(insets3.left, insets4.left), Math.max(insets3.top, insets4.top), Math.max(insets3.right, insets4.right), Math.max(insets3.bottom, insets4.bottom)));
        g.j(view, windowInsetsAnimationCompat, windowInsetsCompat, false);
        duration.addUpdateListener(new ef2(windowInsetsAnimationCompat, windowInsetsCompat, windowInsetsCompat3, i6, view));
        duration.addListener(new c10(windowInsetsAnimationCompat, view, (byte) 4));
        j91.a(view, new e(view, windowInsetsAnimationCompat, boundsCompat, duration));
        this.b = windowInsetsCompat;
        return g.m(view, windowInsets);
    }
}
