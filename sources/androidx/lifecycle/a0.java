package androidx.lifecycle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a0 implements Runnable {
    public final LifecycleRegistry a;
    public final Lifecycle.Event b;
    public boolean c;

    public a0(LifecycleRegistry lifecycleRegistry, Lifecycle.Event event) {
        lifecycleRegistry.getClass();
        event.getClass();
        this.a = lifecycleRegistry;
        this.b = event;
    }

    @Override // java.lang.Runnable
    public final void run() {
        if (this.c) {
            return;
        }
        this.a.handleLifecycleEvent(this.b);
        this.c = true;
    }
}
