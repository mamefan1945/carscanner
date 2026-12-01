package kotlinx.atomicfu;

import defpackage.qb;
import defpackage.qp0;
import java.util.concurrent.atomic.AtomicIntegerFieldUpdater;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class AtomicInt {
    public static final AtomicIntegerFieldUpdater c = AtomicIntegerFieldUpdater.newUpdater(AtomicInt.class, "b");
    public static final /* synthetic */ long d = qb.a.objectFieldOffset(AtomicInt.class.getDeclaredField("b"));
    public final TraceBase a;
    public volatile int b;

    public AtomicInt(int i, TraceBase traceBase) {
        this.a = traceBase;
        this.b = i;
    }

    private final int getValue(Object obj, qp0 qp0Var) {
        qp0Var.getClass();
        return getValue();
    }

    public final int addAndGet(int i) {
        int iAddAndGet = c.addAndGet(this, i);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("addAndGet(" + i + "):" + iAddAndGet);
        }
        return iAddAndGet;
    }

    public final boolean compareAndSet(int i, int i2) {
        boolean zCompareAndSwapInt = qb.a.compareAndSwapInt(this, d, i, i2);
        if (zCompareAndSwapInt) {
            TraceBase.None none = TraceBase.None.INSTANCE;
            TraceBase traceBase = this.a;
            if (traceBase != none) {
                traceBase.append("CAS(" + i + ", " + i2 + ')');
            }
        }
        return zCompareAndSwapInt;
    }

    public final int decrementAndGet() {
        int iDecrementAndGet = c.decrementAndGet(this);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("decAndGet():" + iDecrementAndGet);
        }
        return iDecrementAndGet;
    }

    public final int getAndAdd(int i) {
        int andAdd = c.getAndAdd(this, i);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("getAndAdd(" + i + "):" + andAdd);
        }
        return andAdd;
    }

    public final int getAndDecrement() {
        int andDecrement = c.getAndDecrement(this);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("getAndDec():" + andDecrement);
        }
        return andDecrement;
    }

    public final int getAndIncrement() {
        int andIncrement = c.getAndIncrement(this);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("getAndInc():" + andIncrement);
        }
        return andIncrement;
    }

    public final int getAndSet(int i) {
        int andSet = c.getAndSet(this, i);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("getAndSet(" + i + "):" + andSet);
        }
        return andSet;
    }

    public final TraceBase getTrace() {
        return this.a;
    }

    public final int incrementAndGet() {
        int iIncrementAndGet = c.incrementAndGet(this);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("incAndGet():" + iIncrementAndGet);
        }
        return iIncrementAndGet;
    }

    public final void lazySet(int i) {
        c.lazySet(this, i);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("lazySet(" + i + ')');
        }
    }

    public final void minusAssign(int i) {
        getAndAdd(-i);
    }

    public final void plusAssign(int i) {
        getAndAdd(i);
    }

    public final void setValue(int i) {
        this.b = i;
        TraceBase traceBase = this.a;
        if (traceBase != TraceBase.None.INSTANCE) {
            traceBase.append("set(" + i + ')');
        }
    }

    public final String toString() {
        return String.valueOf(this.b);
    }

    public final int getValue() {
        return this.b;
    }

    private final void setValue(Object obj, qp0 qp0Var, int i) {
        qp0Var.getClass();
        setValue(i);
    }
}
