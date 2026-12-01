package kotlinx.atomicfu.locks;

import defpackage.i22;
import defpackage.pu0;
import defpackage.q10;
import defpackage.t10;
import defpackage.v10;
import defpackage.wm3;
import java.util.concurrent.locks.LockSupport;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ParkingSupport {
    public static final ParkingSupport INSTANCE = new ParkingSupport();

    private ParkingSupport() {
    }

    public final Thread currentThreadHandle() {
        Thread threadCurrentThread = Thread.currentThread();
        threadCurrentThread.getClass();
        return threadCurrentThread;
    }

    /* JADX INFO: renamed from: park-LRDsOJo, reason: not valid java name */
    public final void m71parkLRDsOJo(long j) {
        q10.Companion.getClass();
        if (j == q10.b) {
            LockSupport.park();
        } else {
            LockSupport.parkNanos(q10.j(j, v10.NANOSECONDS));
        }
    }

    /* JADX WARN: Code duplicated, block: B:29:0x00a6  */
    /* JADX WARN: Code duplicated, block: B:30:0x00aa  */
    public final void parkUntil(i22 i22Var) {
        long jB;
        i22Var.getClass();
        long jA = i22Var.a();
        long j = q10.c;
        long j2 = q10.b;
        if (!q10.h(jA)) {
            long j3 = jA >> 1;
            long j4 = j3 * (-1);
            if ((((int) jA) & 1) == 0) {
                if (-2147483647L <= j3 && j3 < 2147483648L) {
                    jB = t10.c(j4);
                } else if (j4 / (-1) == j3) {
                    jB = (-4611686018426999999L > j4 || j4 >= 4611686018427000000L) ? t10.b(j4 / 1000000) : t10.c(j4);
                } else {
                    long j5 = j3 / 1000000;
                    long j6 = j5 * (-1);
                    long j7 = (((j3 - (j5 * 1000000)) * (-1)) / 1000000) + j6;
                    if (j6 / (-1) != j5 || (j7 ^ j6) < 0) {
                        if (Integer.signum(-1) * Long.signum(j3) > 0) {
                            jB = j2;
                        } else {
                            jB = j;
                        }
                    } else {
                        jB = t10.b(wm3.d(j7, new pu0(-4611686018427387903L, 4611686018427387903L)));
                    }
                }
            } else if (j4 / (-1) == j3) {
                jB = t10.b(wm3.d(j4, new pu0(-4611686018427387903L, 4611686018427387903L)));
            } else {
                if (Integer.signum(-1) * Long.signum(j3) > 0) {
                    jB = j2;
                } else {
                    jB = j;
                }
            }
            m71parkLRDsOJo(jB);
        }
        jB = q10.k(jA);
        m71parkLRDsOJo(jB);
    }

    public final void unpark(Thread thread) {
        thread.getClass();
        LockSupport.unpark(thread);
    }
}
