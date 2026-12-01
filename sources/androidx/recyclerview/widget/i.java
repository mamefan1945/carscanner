package androidx.recyclerview.widget;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import android.view.View;
import android.view.ViewPropertyAnimator;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i extends AnimatorListenerAdapter {
    public final /* synthetic */ j a;
    public final /* synthetic */ ViewPropertyAnimator b;
    public final /* synthetic */ View c;
    public final /* synthetic */ l d;

    public i(l lVar, j jVar, ViewPropertyAnimator viewPropertyAnimator, View view) {
        this.d = lVar;
        this.a = jVar;
        this.b = viewPropertyAnimator;
        this.c = view;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        this.b.setListener(null);
        View view = this.c;
        view.setAlpha(1.0f);
        view.setTranslationX(qf.HUE_RED);
        view.setTranslationY(qf.HUE_RED);
        j jVar = this.a;
        RecyclerView.ViewHolder viewHolder = jVar.newHolder;
        l lVar = this.d;
        lVar.dispatchAnimationFinished(viewHolder);
        lVar.r.remove(jVar.newHolder);
        lVar.d();
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationStart(Animator animator) {
    }
}
