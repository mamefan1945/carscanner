package androidx.transition;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o extends TransitionListenerAdapter {
    public final /* synthetic */ Transition a;

    public o(Transition transition) {
        this.a = transition;
    }

    @Override // androidx.transition.TransitionListenerAdapter, androidx.transition.Transition.TransitionListener
    public final void onTransitionEnd(Transition transition) {
        this.a.runAnimators();
        transition.removeListener(this);
    }
}
