package defpackage;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.util.Log;
import android.view.View;
import android.view.ViewGroup;
import androidx.fragment.app.FragmentManager;
import androidx.fragment.app.e;
import androidx.fragment.app.f0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jx extends AnimatorListenerAdapter {
    public final /* synthetic */ ViewGroup a;
    public final /* synthetic */ View b;
    public final /* synthetic */ boolean c;
    public final /* synthetic */ f0 d;
    public final /* synthetic */ e e;

    public jx(ViewGroup viewGroup, View view, boolean z, f0 f0Var, e eVar) {
        this.a = viewGroup;
        this.b = view;
        this.c = z;
        this.d = f0Var;
        this.e = eVar;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        animator.getClass();
        ViewGroup viewGroup = this.a;
        View view = this.b;
        viewGroup.endViewTransition(view);
        boolean z = this.c;
        f0 f0Var = this.d;
        if (z || f0Var.a == ww1.GONE) {
            ww1 ww1Var = f0Var.a;
            view.getClass();
            ww1Var.b(view, viewGroup);
        }
        e eVar = this.e;
        eVar.c.a.c(eVar);
        if (FragmentManager.isLoggingEnabled(2)) {
            Log.v(FragmentManager.TAG, "Animator from operation " + f0Var + " has ended.");
        }
    }
}
