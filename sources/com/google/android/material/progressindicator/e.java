package com.google.android.material.progressindicator;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import androidx.vectordrawable.graphics.drawable.Animatable2Compat;
import defpackage.ds0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e extends AnimatorListenerAdapter {
    public final /* synthetic */ ds0 a;

    public e(ds0 ds0Var) {
        this.a = ds0Var;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        super.onAnimationEnd(animator);
        ds0 ds0Var = this.a;
        ds0Var.a();
        Animatable2Compat.AnimationCallback animationCallback = ds0Var.h;
        if (animationCallback != null) {
            animationCallback.onAnimationEnd(ds0Var.drawable);
        }
    }
}
