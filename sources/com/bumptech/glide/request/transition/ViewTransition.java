package com.bumptech.glide.request.transition;

import android.view.View;
import defpackage.nd2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ViewTransition<R> implements Transition<R> {
    public final nd2 a;

    public ViewTransition(nd2 nd2Var) {
        this.a = nd2Var;
    }

    @Override // com.bumptech.glide.request.transition.Transition
    public boolean transition(R r, Transition.ViewAdapter viewAdapter) {
        View view = viewAdapter.getView();
        if (view == null) {
            return false;
        }
        view.clearAnimation();
        view.startAnimation(this.a.b(view.getContext()));
        return false;
    }
}
