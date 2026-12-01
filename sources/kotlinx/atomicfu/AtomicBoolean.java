package kotlinx.atomicfu;

import defpackage.qb;
import defpackage.qp0;
import java.util.concurrent.atomic.AtomicIntegerFieldUpdater;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class AtomicBoolean {
    public static final AtomicIntegerFieldUpdater c = AtomicIntegerFieldUpdater.newUpdater(AtomicBoolean.class, "b");
    public static final /* synthetic */ long d = qb.a.objectFieldOffset(AtomicBoolean.class.getDeclaredField("b"));
    public final TraceBase a;
    public volatile int b;

    public AtomicBoolean(boolean z, TraceBase traceBase) {
        this.a = traceBase;
        this.b = z ? 1 : 0;
    }

    private final boolean getValue(Object obj, qp0 qp0Var) {
        qp0Var.getClass();
        return getValue();
    }

    public final boolean compareAndSet(boolean z, boolean z2) {
        boolean zCompareAndSwapInt = qb.a.compareAndSwapInt(this, d, z ? 1 : 0, z2 ? 1 : 0);
        if (zCompareAndSwapInt) {
            TraceBase.None none = TraceBase.None.INSTANCE;
            TraceBase traceBase = this.a;
            if (traceBase != none) {
                traceBase.append("CAS(" + z + ", " + z2 + ')');
            }
        }
        return zCompareAndSwapInt;
    }

    public final boolean getAndSet(boolean z) {
        int andSet = c.getAndSet(this, z ? 1 : 0);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("getAndSet(" + z + "):" + andSet);
        }
        return andSet == 1;
    }

    public final TraceBase getTrace() {
        return this.a;
    }

    public final void lazySet(boolean z) {
        c.lazySet(this, z ? 1 : 0);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("lazySet(" + z + ')');
        }
    }

    public final void setValue(boolean z) {
        this.b = z ? 1 : 0;
        TraceBase traceBase = this.a;
        if (traceBase != TraceBase.None.INSTANCE) {
            traceBase.append("set(" + z + ')');
        }
    }

    public final String toString() {
        return String.valueOf(getValue());
    }

    public final boolean getValue() {
        return this.b != 0;
    }

    private final void setValue(Object obj, qp0 qp0Var, boolean z) {
        qp0Var.getClass();
        setValue(z);
    }
}
