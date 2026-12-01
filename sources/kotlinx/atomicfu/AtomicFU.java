package kotlinx.atomicfu;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class AtomicFU {
    public static final <T> AtomicRef<T> atomic(T t, TraceBase traceBase) {
        traceBase.getClass();
        return new AtomicRef<>(t, traceBase);
    }

    public static final <T> AtomicRef<T> atomic(T t) {
        return atomic(t, TraceBase.None.INSTANCE);
    }

    public static final AtomicInt atomic(int i, TraceBase traceBase) {
        traceBase.getClass();
        return new AtomicInt(i, traceBase);
    }

    public static final AtomicInt atomic(int i) {
        return atomic(i, (TraceBase) TraceBase.None.INSTANCE);
    }

    public static final AtomicLong atomic(long j, TraceBase traceBase) {
        traceBase.getClass();
        return new AtomicLong(j, traceBase);
    }

    public static final AtomicLong atomic(long j) {
        return atomic(j, TraceBase.None.INSTANCE);
    }

    public static final AtomicBoolean atomic(boolean z, TraceBase traceBase) {
        traceBase.getClass();
        return new AtomicBoolean(z, traceBase);
    }

    public static final AtomicBoolean atomic(boolean z) {
        return atomic(z, TraceBase.None.INSTANCE);
    }
}
