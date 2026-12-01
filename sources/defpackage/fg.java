package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.view.View;
import com.google.android.material.bottomappbar.BottomAppBar;
import com.google.android.material.floatingactionbutton.FloatingActionButton;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fg extends AnimatorListenerAdapter {
    public final /* synthetic */ byte a;
    public final /* synthetic */ BottomAppBar b;

    public /* synthetic */ fg(BottomAppBar bottomAppBar, byte b) {
        this.a = b;
        this.b = bottomAppBar;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public void onAnimationEnd(Animator animator) {
        byte b = this.a;
        BottomAppBar bottomAppBar = this.b;
        switch (b) {
            case 1:
                int i = BottomAppBar.v0;
                bottomAppBar.W = null;
                break;
            case 2:
                int i2 = BottomAppBar.v0;
                bottomAppBar.n0 = false;
                bottomAppBar.a0 = null;
                break;
            default:
                super.onAnimationEnd(animator);
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationStart(Animator animator) {
        byte b = this.a;
        BottomAppBar bottomAppBar = this.b;
        switch (b) {
            case 0:
                if (!bottomAppBar.n0) {
                    bottomAppBar.E(bottomAppBar.b0, bottomAppBar.o0);
                }
                break;
            case 1:
                int i = BottomAppBar.v0;
                break;
            case 2:
                int i2 = BottomAppBar.v0;
                break;
            default:
                bottomAppBar.t0.onAnimationStart(animator);
                View viewA = bottomAppBar.A();
                FloatingActionButton floatingActionButton = viewA instanceof FloatingActionButton ? (FloatingActionButton) viewA : null;
                if (floatingActionButton != null) {
                    floatingActionButton.setTranslationX(bottomAppBar.getFabTranslationX());
                }
                break;
        }
    }
}
