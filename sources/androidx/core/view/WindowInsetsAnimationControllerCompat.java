package androidx.core.view;

import android.view.WindowInsetsAnimationController;
import androidx.core.graphics.Insets;
import defpackage.k11;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WindowInsetsAnimationControllerCompat {
    public final k11 a;

    public WindowInsetsAnimationControllerCompat(WindowInsetsAnimationController windowInsetsAnimationController) {
        this.a = new k11(windowInsetsAnimationController, (byte) 15);
    }

    public void finish(boolean z) {
        ((WindowInsetsAnimationController) this.a.b).finish(z);
    }

    public float getCurrentAlpha() {
        return ((WindowInsetsAnimationController) this.a.b).getCurrentAlpha();
    }

    public float getCurrentFraction() {
        return ((WindowInsetsAnimationController) this.a.b).getCurrentFraction();
    }

    public Insets getCurrentInsets() {
        return Insets.toCompatInsets(((WindowInsetsAnimationController) this.a.b).getCurrentInsets());
    }

    public Insets getHiddenStateInsets() {
        return Insets.toCompatInsets(((WindowInsetsAnimationController) this.a.b).getHiddenStateInsets());
    }

    public Insets getShownStateInsets() {
        return Insets.toCompatInsets(((WindowInsetsAnimationController) this.a.b).getShownStateInsets());
    }

    public int getTypes() {
        return ((WindowInsetsAnimationController) this.a.b).getTypes();
    }

    public boolean isCancelled() {
        return ((WindowInsetsAnimationController) this.a.b).isCancelled();
    }

    public boolean isFinished() {
        return ((WindowInsetsAnimationController) this.a.b).isFinished();
    }

    public boolean isReady() {
        return (isFinished() || isCancelled()) ? false : true;
    }

    public void setInsetsAndAlpha(Insets insets, float f, float f2) {
        ((WindowInsetsAnimationController) this.a.b).setInsetsAndAlpha(insets == null ? null : insets.toPlatformInsets(), f, f2);
    }
}
