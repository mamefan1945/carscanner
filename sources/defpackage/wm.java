package defpackage;

import android.animation.Animator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wm implements Animator.AnimatorListener {
    public final /* synthetic */ xm a;
    public final /* synthetic */ ym b;

    public wm(ym ymVar, xm xmVar) {
        this.b = ymVar;
        this.a = xmVar;
    }

    @Override // android.animation.Animator.AnimatorListener
    public final void onAnimationRepeat(Animator animator) {
        ym ymVar = this.b;
        xm xmVar = this.a;
        ymVar.a(1.0f, xmVar, true);
        xmVar.k = xmVar.e;
        xmVar.l = xmVar.f;
        xmVar.m = xmVar.g;
        xmVar.a((xmVar.j + 1) % xmVar.i.length);
        if (!ymVar.f) {
            ymVar.e += 1.0f;
            return;
        }
        ymVar.f = false;
        animator.cancel();
        animator.setDuration(1332L);
        animator.start();
        if (xmVar.n) {
            xmVar.n = false;
        }
    }

    @Override // android.animation.Animator.AnimatorListener
    public final void onAnimationStart(Animator animator) {
        this.b.e = qf.HUE_RED;
    }

    @Override // android.animation.Animator.AnimatorListener
    public final void onAnimationCancel(Animator animator) {
    }

    @Override // android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
    }
}
