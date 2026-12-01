package kotlinx.atomicfu;

import defpackage.qb;
import defpackage.qp0;
import java.util.concurrent.atomic.AtomicReferenceFieldUpdater;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class AtomicRef<T> {
    public static final AtomicReferenceFieldUpdater c = AtomicReferenceFieldUpdater.newUpdater(AtomicRef.class, Object.class, "b");
    public static final /* synthetic */ long d = qb.a.objectFieldOffset(AtomicRef.class.getDeclaredField("b"));
    public final TraceBase a;
    public volatile Object b;

    public AtomicRef(Object obj, TraceBase traceBase) {
        this.a = traceBase;
        this.b = obj;
    }

    private final T getValue(Object obj, qp0 qp0Var) {
        qp0Var.getClass();
        return getValue();
    }

    public final boolean compareAndSet(T t, T t2) {
        AtomicRef<T> atomicRef;
        T t3;
        T t4;
        boolean z;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = d;
            atomicRef = this;
            t3 = t;
            t4 = t2;
            if (unsafe.compareAndSwapObject(atomicRef, j, t3, t4)) {
                z = true;
                break;
            }
            if (unsafe.getObjectVolatile(atomicRef, j) != t3) {
                z = false;
                break;
            }
            this = atomicRef;
            t = t3;
            t2 = t4;
        }
        if (z) {
            TraceBase.None none = TraceBase.None.INSTANCE;
            TraceBase traceBase = atomicRef.a;
            if (traceBase != none) {
                traceBase.append("CAS(" + t3 + ", " + t4 + ')');
            }
        }
        return z;
    }

    public final T getAndSet(T t) {
        T t2 = (T) qb.a(d, this, t);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("getAndSet(" + t + "):" + t2);
        }
        return t2;
    }

    public final TraceBase getTrace() {
        return this.a;
    }

    public final void lazySet(T t) {
        c.lazySet(this, t);
        TraceBase.None none = TraceBase.None.INSTANCE;
        TraceBase traceBase = this.a;
        if (traceBase != none) {
            traceBase.append("lazySet(" + t + ')');
        }
    }

    public final void setValue(T t) {
        this.b = t;
        TraceBase traceBase = this.a;
        if (traceBase != TraceBase.None.INSTANCE) {
            traceBase.append("set(" + t + ')');
        }
    }

    public final String toString() {
        return String.valueOf(this.b);
    }

    public final T getValue() {
        return (T) this.b;
    }

    private final void setValue(Object obj, qp0 qp0Var, T t) {
        qp0Var.getClass();
        setValue(t);
    }
}
