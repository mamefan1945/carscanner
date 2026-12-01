package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import androidx.appcompat.widget.ActionMenuView;
import com.google.android.material.bottomappbar.BottomAppBar;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jg extends AnimatorListenerAdapter {
    public final /* synthetic */ ActionMenuView a;
    public final /* synthetic */ int b;
    public final /* synthetic */ boolean c;
    public boolean cancelled;
    public final /* synthetic */ BottomAppBar d;

    public jg(BottomAppBar bottomAppBar, ActionMenuView actionMenuView, int i, boolean z) {
        this.d = bottomAppBar;
        this.a = actionMenuView;
        this.b = i;
        this.c = z;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationCancel(Animator animator) {
        this.cancelled = true;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        if (this.cancelled) {
            return;
        }
        BottomAppBar bottomAppBar = this.d;
        int i = bottomAppBar.m0;
        boolean z = i != 0;
        if (i != 0) {
            bottomAppBar.m0 = 0;
            bottomAppBar.getMenu().clear();
            bottomAppBar.inflateMenu(i);
        }
        bottomAppBar.F(this.a, this.b, this.c, z);
    }
}
