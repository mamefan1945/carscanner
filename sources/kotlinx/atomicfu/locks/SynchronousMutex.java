package kotlinx.atomicfu.locks;

import defpackage.hu0;
import defpackage.p10;
import defpackage.q10;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.locks.ReentrantLock;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class SynchronousMutex {
    public final ReentrantLock a = new ReentrantLock();

    public final void lock() {
        this.a.lock();
    }

    public final boolean tryLock() {
        return this.a.tryLock();
    }

    /* JADX INFO: renamed from: tryLock-LRDsOJo, reason: not valid java name */
    public final boolean m72tryLockLRDsOJo(long j) {
        long j2 = j >> 1;
        p10 p10Var = q10.Companion;
        if ((((int) j) & 1) != 0) {
            if (j2 > 9223372036854L) {
                j2 = hu0.MAX_VALUE;
            } else {
                j2 = j2 < -9223372036854L ? Long.MIN_VALUE : j2 * 1000000;
            }
        }
        return this.a.tryLock(j2, TimeUnit.NANOSECONDS);
    }

    public final void unlock() {
        this.a.unlock();
    }
}
