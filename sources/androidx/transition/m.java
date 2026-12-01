package androidx.transition;

import defpackage.ib;
import java.util.ArrayList;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m extends TransitionListenerAdapter {
    public final /* synthetic */ ib a;
    public final /* synthetic */ n b;

    public m(n nVar, ib ibVar) {
        this.b = nVar;
        this.a = ibVar;
    }

    @Override // androidx.transition.TransitionListenerAdapter, androidx.transition.Transition.TransitionListener
    public final void onTransitionEnd(Transition transition) {
        ((ArrayList) this.a.get(this.b.b)).remove(transition);
        transition.removeListener(this);
    }
}
