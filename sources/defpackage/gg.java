package defpackage;

import android.animation.AnimatorSet;
import android.view.View;
import androidx.core.view.WindowInsetsCompat;
import com.google.android.material.bottomappbar.BottomAppBar;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gg implements sd2 {
    public final /* synthetic */ BottomAppBar a;

    public /* synthetic */ gg(BottomAppBar bottomAppBar) {
        this.a = bottomAppBar;
    }

    @Override // defpackage.sd2
    public WindowInsetsCompat a(View view, WindowInsetsCompat windowInsetsCompat, td2 td2Var) {
        boolean z;
        BottomAppBar bottomAppBar = this.a;
        if (bottomAppBar.j0) {
            bottomAppBar.q0 = windowInsetsCompat.getSystemWindowInsetBottom();
        }
        boolean z2 = false;
        if (bottomAppBar.k0) {
            z = bottomAppBar.s0 != windowInsetsCompat.getSystemWindowInsetLeft();
            bottomAppBar.s0 = windowInsetsCompat.getSystemWindowInsetLeft();
        } else {
            z = false;
        }
        if (bottomAppBar.l0) {
            boolean z3 = bottomAppBar.r0 != windowInsetsCompat.getSystemWindowInsetRight();
            bottomAppBar.r0 = windowInsetsCompat.getSystemWindowInsetRight();
            z2 = z3;
        }
        if (!z && !z2) {
            return windowInsetsCompat;
        }
        AnimatorSet animatorSet = bottomAppBar.a0;
        if (animatorSet != null) {
            animatorSet.cancel();
        }
        AnimatorSet animatorSet2 = bottomAppBar.W;
        if (animatorSet2 != null) {
            animatorSet2.cancel();
        }
        bottomAppBar.setCutoutStateAndTranslateFab();
        bottomAppBar.setActionMenuViewPosition();
        return windowInsetsCompat;
    }
}
