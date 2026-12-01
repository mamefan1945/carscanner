package defpackage;

import java.util.concurrent.atomic.AtomicIntegerFieldUpdater;
import java.util.concurrent.atomic.AtomicLongFieldUpdater;
import java.util.concurrent.atomic.AtomicReferenceArray;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public class ms1 {
    public static final /* synthetic */ AtomicLongFieldUpdater c;
    public static final /* synthetic */ AtomicLongFieldUpdater d;
    public static final /* synthetic */ AtomicIntegerFieldUpdater e;
    public static final /* synthetic */ long f;
    public static final /* synthetic */ long g;
    public static final /* synthetic */ long h;
    private volatile /* synthetic */ int _availablePermits$volatile;
    public final int a;
    public final fj b;
    private volatile /* synthetic */ long deqIdx$volatile;
    private volatile /* synthetic */ long enqIdx$volatile;
    private volatile /* synthetic */ Object head$volatile;
    private volatile /* synthetic */ Object tail$volatile;

    static {
        Unsafe unsafe = qb.a;
        g = unsafe.objectFieldOffset(ms1.class.getDeclaredField("head$volatile"));
        c = AtomicLongFieldUpdater.newUpdater(ms1.class, "deqIdx$volatile");
        h = unsafe.objectFieldOffset(ms1.class.getDeclaredField("tail$volatile"));
        d = AtomicLongFieldUpdater.newUpdater(ms1.class, "enqIdx$volatile");
        e = AtomicIntegerFieldUpdater.newUpdater(ms1.class, "_availablePermits$volatile");
        f = unsafe.objectFieldOffset(ms1.class.getDeclaredField("_availablePermits$volatile"));
    }

    public ms1(int i) {
        this.a = i;
        if (i <= 0) {
            p5.i(b2.j(i, "Semaphore should have at least 1 permit, but had "));
            throw null;
        }
        if (i < 0) {
            p5.i(b2.j(i, "The number of acquired permits should be in 0.."));
            throw null;
        }
        ps1 ps1Var = new ps1(0L, null, 2);
        this.head$volatile = ps1Var;
        this.tail$volatile = ps1Var;
        this._availablePermits$volatile = i;
        this.b = new fj(this, (byte) 1);
    }

    public final boolean b(ee2 ee2Var) {
        Object objJ;
        Unsafe unsafe;
        ms1 ms1Var = this;
        Unsafe unsafe2 = qb.a;
        long j = h;
        ps1 ps1Var = (ps1) unsafe2.getObjectVolatile(ms1Var, j);
        long andIncrement = d.getAndIncrement(ms1Var);
        ks1 ks1Var = ks1.INSTANCE;
        long j2 = andIncrement / ((long) os1.f);
        loop0: while (true) {
            objJ = im0.j(ps1Var, j2, ks1Var);
            if (y23.m(objJ)) {
                break;
            }
            js1 js1VarL = y23.l(objJ);
            while (true) {
                js1 js1Var = (js1) qb.a.getObjectVolatile(ms1Var, j);
                if (js1Var.id >= js1VarL.id) {
                    ms1Var = this;
                    break loop0;
                }
                if (!js1VarL.j()) {
                    break;
                }
                do {
                    unsafe = qb.a;
                    ms1Var = this;
                    if (unsafe.compareAndSwapObject(ms1Var, h, js1Var, js1VarL)) {
                        if (!js1Var.f()) {
                            break loop0;
                        }
                        js1Var.e();
                        break loop0;
                    }
                } while (unsafe.getObjectVolatile(ms1Var, j) == js1Var);
                if (js1VarL.f()) {
                    js1VarL.e();
                }
            }
            ms1Var = this;
        }
        ps1 ps1Var2 = (ps1) y23.l(objJ);
        AtomicReferenceArray atomicReferenceArray = ps1Var2.f;
        int i = (int) (andIncrement % ((long) os1.f));
        while (!atomicReferenceArray.compareAndSet(i, null, ee2Var)) {
            if (atomicReferenceArray.get(i) != null) {
                i02 i02Var = os1.b;
                i02 i02Var2 = os1.c;
                while (!atomicReferenceArray.compareAndSet(i, i02Var, i02Var2)) {
                    if (atomicReferenceArray.get(i) != i02Var) {
                        return false;
                    }
                }
                ((ej) ee2Var).h(w82.INSTANCE, ms1Var.b);
                return true;
            }
        }
        ee2Var.a(ps1Var2, i);
        return true;
    }

    public final void d() {
        Unsafe unsafe;
        long j;
        int intVolatile;
        int i;
        Object objJ;
        boolean z;
        Unsafe unsafe2;
        do {
            int andIncrement = e.getAndIncrement(this);
            int i2 = this.a;
            if (andIncrement >= i2) {
                do {
                    unsafe = qb.a;
                    j = f;
                    intVolatile = unsafe.getIntVolatile(this, j);
                    i = this.a;
                    if (intVolatile <= i) {
                        break;
                    }
                } while (!unsafe.compareAndSwapInt(this, j, intVolatile, i));
                throw new IllegalStateException(("The number of released permits cannot be greater than " + i2).toString());
            }
            if (andIncrement >= 0) {
                return;
            }
            Unsafe unsafe3 = qb.a;
            long j2 = g;
            ps1 ps1Var = (ps1) unsafe3.getObjectVolatile(this, j2);
            long andIncrement2 = c.getAndIncrement(this);
            long j3 = andIncrement2 / ((long) os1.f);
            ls1 ls1Var = ls1.INSTANCE;
            while (true) {
                objJ = im0.j(ps1Var, j3, ls1Var);
                if (!y23.m(objJ)) {
                    js1 js1VarL = y23.l(objJ);
                    while (true) {
                        js1 js1Var = (js1) qb.a.getObjectVolatile(this, j2);
                        if (js1Var.id >= js1VarL.id) {
                            break;
                        }
                        if (!js1VarL.j()) {
                            break;
                        }
                        do {
                            unsafe2 = qb.a;
                            if (unsafe2.compareAndSwapObject(this, g, js1Var, js1VarL)) {
                                if (!js1Var.f()) {
                                    break;
                                }
                                js1Var.e();
                                break;
                            }
                        } while (unsafe2.getObjectVolatile(this, j2) == js1Var);
                        if (js1VarL.f()) {
                            js1VarL.e();
                        }
                    }
                } else {
                    break;
                }
            }
            ps1 ps1Var2 = (ps1) y23.l(objJ);
            AtomicReferenceArray atomicReferenceArray = ps1Var2.f;
            ps1Var2.b();
            z = false;
            if (ps1Var2.id <= j3) {
                int i3 = (int) (andIncrement2 % ((long) os1.f));
                Object andSet = atomicReferenceArray.getAndSet(i3, os1.b);
                if (andSet == null) {
                    int i4 = os1.a;
                    int i5 = 0;
                    while (true) {
                        if (i5 >= i4) {
                            i02 i02Var = os1.b;
                            i02 i02Var2 = os1.d;
                            do {
                                if (atomicReferenceArray.compareAndSet(i3, i02Var, i02Var2)) {
                                    z = true;
                                    break;
                                }
                            } while (atomicReferenceArray.get(i3) == i02Var);
                            z = !z;
                            break;
                        }
                        if (atomicReferenceArray.get(i3) == os1.c) {
                            z = true;
                            break;
                        }
                        i5++;
                    }
                } else if (andSet != os1.e) {
                    if (!(andSet instanceof ej)) {
                        cs.j(andSet, "unexpected: ");
                        return;
                    }
                    ej ejVar = (ej) andSet;
                    i02 i02VarD = ejVar.d(w82.INSTANCE, this.b);
                    if (i02VarD != null) {
                        ejVar.o(i02VarD);
                        z = true;
                        break;
                        break;
                    }
                }
            }
        } while (!z);
    }
}
