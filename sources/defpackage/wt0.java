package defpackage;

import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class wt0 {
    public static final /* synthetic */ long a = qb.a.objectFieldOffset(wt0.class.getDeclaredField("_cur$volatile"));
    private volatile /* synthetic */ Object _cur$volatile = new zt0(8, false);

    public final boolean a(Runnable runnable) {
        wt0 wt0Var;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = a;
            zt0 zt0Var = (zt0) unsafe.getObjectVolatile(this, j);
            int iA = zt0Var.a(runnable);
            if (iA == 0) {
                return true;
            }
            if (iA == 1) {
                zt0 zt0VarC = zt0Var.c();
                while (true) {
                    Unsafe unsafe2 = qb.a;
                    wt0Var = this;
                    if (unsafe2.compareAndSwapObject(wt0Var, a, zt0Var, zt0VarC) || unsafe2.getObjectVolatile(wt0Var, j) != zt0Var) {
                        break;
                    }
                    this = wt0Var;
                }
            } else {
                if (iA == 2) {
                    return false;
                }
                wt0Var = this;
            }
            this = wt0Var;
        }
    }

    public final void b() {
        wt0 wt0Var;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = a;
            zt0 zt0Var = (zt0) unsafe.getObjectVolatile(this, j);
            if (zt0Var.b()) {
                return;
            }
            zt0 zt0VarC = zt0Var.c();
            while (true) {
                wt0Var = this;
                if (qb.a.compareAndSwapObject(wt0Var, a, zt0Var, zt0VarC) || qb.a.getObjectVolatile(wt0Var, j) != zt0Var) {
                    break;
                } else {
                    this = wt0Var;
                }
            }
            this = wt0Var;
        }
    }

    public final int c() {
        zt0 zt0Var = (zt0) qb.a.getObjectVolatile(this, a);
        zt0Var.getClass();
        long longVolatile = qb.a.getLongVolatile(zt0Var, zt0.f);
        return 1073741823 & (((int) ((longVolatile & zt0.TAIL_MASK) >> 30)) - ((int) (zt0.HEAD_MASK & longVolatile)));
    }

    public final Object d() {
        wt0 wt0Var;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = a;
            zt0 zt0Var = (zt0) unsafe.getObjectVolatile(this, j);
            Object objD = zt0Var.d();
            if (objD != zt0.REMOVE_FROZEN) {
                return objD;
            }
            zt0 zt0VarC = zt0Var.c();
            while (true) {
                wt0Var = this;
                if (qb.a.compareAndSwapObject(wt0Var, a, zt0Var, zt0VarC) || qb.a.getObjectVolatile(wt0Var, j) != zt0Var) {
                    break;
                }
                this = wt0Var;
            }
            this = wt0Var;
        }
    }
}
