package com.google.android.material.progressindicator;

import android.animation.Animator;
import android.animation.AnimatorListenerAdapter;
import androidx.vectordrawable.graphics.drawable.Animatable2Compat;
import defpackage.um;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends AnimatorListenerAdapter {
    public final /* synthetic */ um a;

    public a(um umVar) {
        this.a = umVar;
    }

    @Override // android.animation.AnimatorListenerAdapter, android.animation.Animator.AnimatorListener
    public final void onAnimationEnd(Animator animator) {
        super.onAnimationEnd(animator);
        um umVar = this.a;
        umVar.a();
        Animatable2Compat.AnimationCallback animationCallback = umVar.h;
        if (animationCallback != null) {
            animationCallback.onAnimationEnd(umVar.drawable);
        }
    }
}
