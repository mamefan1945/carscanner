package defpackage;

import androidx.tracing.Trace;
import java.util.concurrent.atomic.AtomicIntegerFieldUpdater;
import java.util.concurrent.atomic.AtomicReferenceArray;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ch2 {
    public static final /* synthetic */ AtomicIntegerFieldUpdater b;
    public static final /* synthetic */ AtomicIntegerFieldUpdater c;
    public static final /* synthetic */ long d;
    public static final /* synthetic */ long e;
    public static final /* synthetic */ long f;
    public static final /* synthetic */ long g;
    public final AtomicReferenceArray a = new AtomicReferenceArray(128);
    private volatile /* synthetic */ int blockingTasksInBuffer$volatile;
    private volatile /* synthetic */ int consumerIndex$volatile;
    private volatile /* synthetic */ Object lastScheduledTask$volatile;
    private volatile /* synthetic */ int producerIndex$volatile;

    static {
        Unsafe unsafe = qb.a;
        f = unsafe.objectFieldOffset(ch2.class.getDeclaredField("lastScheduledTask$volatile"));
        b = AtomicIntegerFieldUpdater.newUpdater(ch2.class, "producerIndex$volatile");
        g = unsafe.objectFieldOffset(ch2.class.getDeclaredField("producerIndex$volatile"));
        e = unsafe.objectFieldOffset(ch2.class.getDeclaredField("consumerIndex$volatile"));
        c = AtomicIntegerFieldUpdater.newUpdater(ch2.class, "blockingTasksInBuffer$volatile");
        d = unsafe.objectFieldOffset(ch2.class.getDeclaredField("blockingTasksInBuffer$volatile"));
    }

    public final b12 a(b12 b12Var) {
        if (b() == 127) {
            return b12Var;
        }
        if (b12Var.taskContext) {
            c.incrementAndGet(this);
        }
        int intVolatile = qb.a.getIntVolatile(this, g) & Trace.MAX_TRACE_LABEL_LENGTH;
        while (true) {
            AtomicReferenceArray atomicReferenceArray = this.a;
            if (atomicReferenceArray.get(intVolatile) == null) {
                atomicReferenceArray.lazySet(intVolatile, b12Var);
                b.incrementAndGet(this);
                return null;
            }
            Thread.yield();
        }
    }

    public final int b() {
        return qb.a.getIntVolatile(this, g) - qb.a.getIntVolatile(this, e);
    }

    public final b12 c() {
        b12 b12Var;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = e;
            int intVolatile = unsafe.getIntVolatile(this, j);
            if (intVolatile - unsafe.getIntVolatile(this, g) == 0) {
                return null;
            }
            int i = intVolatile & Trace.MAX_TRACE_LABEL_LENGTH;
            ch2 ch2Var = this;
            if (unsafe.compareAndSwapInt(ch2Var, j, intVolatile, intVolatile + 1) && (b12Var = (b12) ch2Var.a.getAndSet(i, null)) != null) {
                if (b12Var.taskContext) {
                    c.decrementAndGet(ch2Var);
                }
                return b12Var;
            }
            this = ch2Var;
        }
    }

    public final b12 d(int i, boolean z) {
        int i2 = i & Trace.MAX_TRACE_LABEL_LENGTH;
        AtomicReferenceArray atomicReferenceArray = this.a;
        b12 b12Var = (b12) atomicReferenceArray.get(i2);
        if (b12Var != null && b12Var.taskContext == z) {
            while (!atomicReferenceArray.compareAndSet(i2, b12Var, null)) {
                if (atomicReferenceArray.get(i2) != b12Var) {
                }
            }
            if (z) {
                c.decrementAndGet(this);
            }
            return b12Var;
        }
        return null;
    }
}
