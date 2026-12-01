package androidx.lifecycle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o {
    public Lifecycle.State a;
    public n b;

    public final void a(LifecycleOwner lifecycleOwner, Lifecycle.Event event) {
        Lifecycle.State targetState = event.getTargetState();
        Lifecycle.State state = this.a;
        if (targetState != null && targetState.compareTo(state) < 0) {
            state = targetState;
        }
        this.a = state;
        this.b.i(lifecycleOwner, event);
        this.a = targetState;
    }
}
