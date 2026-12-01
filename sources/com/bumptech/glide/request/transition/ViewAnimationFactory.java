package com.bumptech.glide.request.transition;

import android.view.animation.Animation;
import com.bumptech.glide.load.DataSource;
import defpackage.k11;
import defpackage.l42;
import defpackage.nd2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ViewAnimationFactory<R> implements TransitionFactory<R> {
    public final nd2 a;
    public ViewTransition b;

    public ViewAnimationFactory(Animation animation) {
        this(new k11(animation, (byte) 10));
    }

    @Override // com.bumptech.glide.request.transition.TransitionFactory
    public Transition<R> build(DataSource dataSource, boolean z) {
        if (dataSource == DataSource.MEMORY_CACHE || !z) {
            return NoTransition.get();
        }
        ViewTransition viewTransition = this.b;
        if (viewTransition != null) {
            return viewTransition;
        }
        ViewTransition viewTransition2 = new ViewTransition(this.a);
        this.b = viewTransition2;
        return viewTransition2;
    }

    public ViewAnimationFactory(int i) {
        this(new l42(i));
    }

    public ViewAnimationFactory(nd2 nd2Var) {
        this.a = nd2Var;
    }
}
