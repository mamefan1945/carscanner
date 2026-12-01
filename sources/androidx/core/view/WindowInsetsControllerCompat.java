package androidx.core.view;

import android.os.Build;
import android.os.CancellationSignal;
import android.view.View;
import android.view.Window;
import android.view.WindowInsetsController;
import android.view.animation.Interpolator;
import defpackage.k11;
import defpackage.vf2;
import defpackage.wf2;
import defpackage.zf2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WindowInsetsControllerCompat {
    public static final int BEHAVIOR_DEFAULT = 1;

    @Deprecated
    public static final int BEHAVIOR_SHOW_BARS_BY_SWIPE = 1;

    @Deprecated
    public static final int BEHAVIOR_SHOW_BARS_BY_TOUCH = 0;
    public static final int BEHAVIOR_SHOW_TRANSIENT_BARS_BY_SWIPE = 2;
    public final s a;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public interface OnControllableInsetsChangedListener {
        void onControllableInsetsChanged(WindowInsetsControllerCompat windowInsetsControllerCompat, int i);
    }

    public WindowInsetsControllerCompat(Window window, View view) {
        k11 k11Var = new k11(view);
        int i = Build.VERSION.SDK_INT;
        if (i >= 35) {
            this.a = new zf2(window, this, k11Var);
            return;
        }
        if (i >= 30) {
            this.a = new r(window, this, k11Var);
        } else if (i >= 26) {
            this.a = new wf2(window, k11Var);
        } else {
            this.a = new vf2(window, k11Var);
        }
    }

    @Deprecated
    public static WindowInsetsControllerCompat toWindowInsetsControllerCompat(WindowInsetsController windowInsetsController) {
        return new WindowInsetsControllerCompat(windowInsetsController);
    }

    public void addOnControllableInsetsChangedListener(OnControllableInsetsChangedListener onControllableInsetsChangedListener) {
        this.a.a(onControllableInsetsChangedListener);
    }

    public void controlWindowInsetsAnimation(int i, long j, Interpolator interpolator, CancellationSignal cancellationSignal, WindowInsetsAnimationControlListenerCompat windowInsetsAnimationControlListenerCompat) {
        this.a.b(i, j, interpolator, cancellationSignal, windowInsetsAnimationControlListenerCompat);
    }

    public int getSystemBarsBehavior() {
        return this.a.c();
    }

    public void hide(int i) {
        this.a.d(i);
    }

    public boolean isAppearanceLightNavigationBars() {
        return this.a.e();
    }

    public boolean isAppearanceLightStatusBars() {
        return this.a.f();
    }

    public void removeOnControllableInsetsChangedListener(OnControllableInsetsChangedListener onControllableInsetsChangedListener) {
        this.a.g(onControllableInsetsChangedListener);
    }

    public void setAppearanceLightNavigationBars(boolean z) {
        this.a.h(z);
    }

    public void setAppearanceLightStatusBars(boolean z) {
        this.a.i(z);
    }

    public void setSystemBarsBehavior(int i) {
        this.a.j(i);
    }

    public void show(int i) {
        this.a.k(i);
    }

    @Deprecated
    private WindowInsetsControllerCompat(WindowInsetsController windowInsetsController) {
        if (Build.VERSION.SDK_INT >= 35) {
            this.a = new zf2(windowInsetsController, this, new k11(windowInsetsController));
        } else {
            this.a = new r(windowInsetsController, this, new k11(windowInsetsController));
        }
    }
}
