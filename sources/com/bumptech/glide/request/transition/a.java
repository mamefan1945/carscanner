package com.bumptech.glide.request.transition;

import android.graphics.drawable.BitmapDrawable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a implements Transition {
    public final Transition a;
    public final /* synthetic */ BitmapContainerTransitionFactory b;

    public a(BitmapContainerTransitionFactory bitmapContainerTransitionFactory, Transition transition) {
        this.b = bitmapContainerTransitionFactory;
        this.a = transition;
    }

    @Override // com.bumptech.glide.request.transition.Transition
    public final boolean transition(Object obj, Transition.ViewAdapter viewAdapter) {
        return this.a.transition(new BitmapDrawable(viewAdapter.getView().getResources(), this.b.getBitmap(obj)), viewAdapter);
    }
}
