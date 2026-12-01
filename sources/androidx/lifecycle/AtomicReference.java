package androidx.lifecycle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AtomicReference<V> {
    public final java.util.concurrent.atomic.AtomicReference a;

    public AtomicReference(V v) {
        this.a = new java.util.concurrent.atomic.AtomicReference(v);
    }

    public final boolean compareAndSet(V v, V v2) {
        java.util.concurrent.atomic.AtomicReference atomicReference;
        do {
            atomicReference = this.a;
            if (atomicReference.compareAndSet(v, v2)) {
                return true;
            }
        } while (atomicReference.get() == v);
        return false;
    }

    public final V get() {
        return (V) this.a.get();
    }
}
