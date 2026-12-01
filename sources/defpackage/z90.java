package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import com.google.android.material.floatingactionbutton.FloatingActionButton;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class z90 extends AnimatorListenerAdapter {
    public boolean a;
    public final /* synthetic */ boolean b;
    public final /* synthetic */ g9 c;
    public final /* synthetic */ fa0 d;

    public z90(fa0 fa0Var, boolean z, g9 g9Var) {
        this.d = fa0Var;
        this.b = z;
        this.c = g9Var;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationCancel(Animator animator) {
        this.a = true;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        fa0 fa0Var = this.d;
        fa0Var.q = (byte) 0;
        fa0Var.l = null;
        if (this.a) {
            return;
        }
        FloatingActionButton floatingActionButton = fa0Var.u;
        boolean z = this.b;
        floatingActionButton.a(z ? 8 : 4, z);
        g9 g9Var = this.c;
        if (g9Var != null) {
            ((ia3) g9Var.b).e((FloatingActionButton) g9Var.c);
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationStart(Animator animator) {
        fa0 fa0Var = this.d;
        fa0Var.u.a(0, this.b);
        fa0Var.q = (byte) 1;
        fa0Var.l = animator;
        this.a = false;
    }
}
