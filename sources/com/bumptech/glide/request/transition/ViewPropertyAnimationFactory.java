package com.bumptech.glide.request.transition;

import com.bumptech.glide.load.DataSource;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ViewPropertyAnimationFactory<R> implements TransitionFactory<R> {
    public final ViewPropertyTransition.Animator a;
    public ViewPropertyTransition b;

    public ViewPropertyAnimationFactory(ViewPropertyTransition.Animator animator) {
        this.a = animator;
    }

    @Override // com.bumptech.glide.request.transition.TransitionFactory
    public Transition<R> build(DataSource dataSource, boolean z) {
        if (dataSource == DataSource.MEMORY_CACHE || !z) {
            return NoTransition.get();
        }
        ViewPropertyTransition viewPropertyTransition = this.b;
        if (viewPropertyTransition != null) {
            return viewPropertyTransition;
        }
        ViewPropertyTransition viewPropertyTransition2 = new ViewPropertyTransition(this.a);
        this.b = viewPropertyTransition2;
        return viewPropertyTransition2;
    }
}
