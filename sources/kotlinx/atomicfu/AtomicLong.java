package kotlinx.atomicfu;

import defpackage.qb;
import defpackage.qp0;
import java.util.concurrent.atomic.AtomicLongFieldUpdater;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class AtomicLong {
    public static final AtomicLongFieldUpdater c = AtomicLongFieldUpdater.newUpdater(AtomicLong.class, "b");
    public static final /* synthetic */ long d = qb.a.objectFieldOffset(AtomicLong.class.getDeclaredField("b"));
    public final TraceBase a;
    public volatile long b;

    public AtomicLong(long j, TraceBase traceBase) {
        this.a = traceBase;
        this.b = j;
    }

    private final long getValue(Object obj, qp0 qp0Var) {
        qp0Var.getClass();
        return getValue();
    }

    public final long addAndGet(long j) {
        long jAddAndGet = c.addAndGet(this, j);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("addAndGet(" + j + "):" + jAddAndGet);
        }
        return jAddAndGet;
    }

    public final boolean compareAndSet(long j, long j2) {
        boolean zCompareAndSwapLong = qb.a.compareAndSwapLong(this, d, j, j2);
        if (zCompareAndSwapLong) {
            TraceBase.None none = TraceBase.None.INSTANCE;
            TraceBase traceBase = this.a;
            if (traceBase != none) {
                traceBase.append("CAS(" + j + ", " + j2 + ')');
            }
        }
        return zCompareAndSwapLong;
    }

    public final long decrementAndGet() {
        long jDecrementAndGet = c.decrementAndGet(this);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("decAndGet():" + jDecrementAndGet);
        }
        return jDecrementAndGet;
    }

    public final long getAndAdd(long j) {
        long andAdd = c.getAndAdd(this, j);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("getAndAdd(" + j + "):" + andAdd);
        }
        return andAdd;
    }

    public final long getAndDecrement() {
        long andDecrement = c.getAndDecrement(this);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("getAndDec():" + andDecrement);
        }
        return andDecrement;
    }

    public final long getAndIncrement() {
        long andIncrement = c.getAndIncrement(this);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("getAndInc():" + andIncrement);
        }
        return andIncrement;
    }

    public final long getAndSet(long j) {
        long andSet = c.getAndSet(this, j);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("getAndSet(" + j + "):" + andSet);
        }
        return andSet;
    }

    public final TraceBase getTrace() {
        return this.a;
    }

    public final long incrementAndGet() {
        long jIncrementAndGet = c.incrementAndGet(this);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("incAndGet():" + jIncrementAndGet);
        }
        return jIncrementAndGet;
    }

    public final void lazySet(long j) {
        c.lazySet(this, j);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("lazySet(" + j + ')');
        }
    }

    public final void minusAssign(long j) {
        getAndAdd(-j);
    }

    public final void plusAssign(long j) {
        getAndAdd(j);
    }

    public final void setValue(long j) {
        this.b = j;
        TraceBase traceBase = this.a;
        if (traceBase != TraceBase.None.INSTANCE) {
            traceBase.append("set(" + j + ')');
        }
    }

    public final String toString() {
        return String.valueOf(this.b);
    }

    public final long getValue() {
        return this.b;
    }

    private final void setValue(Object obj, qp0 qp0Var, long j) {
        qp0Var.getClass();
        setValue(j);
    }
}
