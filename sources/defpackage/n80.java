package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.view.View;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class n80 extends AnimatorListenerAdapter {
    public final /* synthetic */ byte a = 1;
    public final /* synthetic */ boolean b;
    public final /* synthetic */ Object c;
    public final /* synthetic */ Object d;

    public n80(boolean z, View view, View view2) {
        this.b = z;
        this.c = view;
        this.d = view2;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        byte b = this.a;
        Object obj = this.c;
        Object obj2 = this.d;
        switch (b) {
            case 0:
                View view = (View) obj2;
                if (!this.b) {
                    ((View) obj).setVisibility(4);
                    view.setAlpha(1.0f);
                    view.setVisibility(0);
                }
                break;
            default:
                fa0 fa0Var = (fa0) obj2;
                fa0Var.q = (byte) 0;
                fa0Var.l = null;
                g9 g9Var = (g9) obj;
                if (g9Var != null) {
                    ((ia3) g9Var.b).f();
                }
                break;
        }
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationStart(Animator animator) {
        byte b = this.a;
        boolean z = this.b;
        Object obj = this.d;
        switch (b) {
            case 0:
                View view = (View) obj;
                if (z) {
                    ((View) this.c).setVisibility(0);
                    view.setAlpha(qf.HUE_RED);
                    view.setVisibility(4);
                }
                break;
            default:
                fa0 fa0Var = (fa0) obj;
                fa0Var.u.a(0, z);
                fa0Var.q = (byte) 2;
                fa0Var.l = animator;
                break;
        }
    }

    public n80(fa0 fa0Var, boolean z, g9 g9Var) {
        this.d = fa0Var;
        this.b = z;
        this.c = g9Var;
    }
}
