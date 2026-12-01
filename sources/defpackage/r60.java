package defpackage;

import java.util.concurrent.locks.LockSupport;
import kotlin.coroutines.CoroutineContext;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class r60 extends m60 implements ux {
    public static final /* synthetic */ long f;
    public static final /* synthetic */ long g;
    public static final /* synthetic */ long h;
    public static final /* synthetic */ int i = 0;
    private volatile /* synthetic */ Object _delayed$volatile;
    private volatile /* synthetic */ int _isCompleted$volatile;
    private volatile /* synthetic */ Object _queue$volatile;

    static {
        Unsafe unsafe = qb.a;
        h = unsafe.objectFieldOffset(r60.class.getDeclaredField("_queue$volatile"));
        f = unsafe.objectFieldOffset(r60.class.getDeclaredField("_delayed$volatile"));
        g = unsafe.objectFieldOffset(r60.class.getDeclaredField("_isCompleted$volatile"));
    }

    @Override // defpackage.m60
    public final long L() {
        Unsafe unsafe;
        r60 r60Var;
        Unsafe unsafe2;
        Runnable runnable;
        p60 p60Var;
        i02 i02Var = d72.b;
        long j = h;
        if (!M()) {
            O();
            loop0: while (true) {
                unsafe = qb.a;
                Object objectVolatile = unsafe.getObjectVolatile(this, j);
                if (objectVolatile == null) {
                    r60Var = this;
                } else if (objectVolatile instanceof zt0) {
                    zt0 zt0Var = (zt0) objectVolatile;
                    Object objD = zt0Var.d();
                    if (objD != zt0.REMOVE_FROZEN) {
                        Runnable runnable2 = (Runnable) objD;
                        r60Var = this;
                        runnable = runnable2;
                        unsafe2 = unsafe;
                        break;
                    }
                    zt0 zt0VarC = zt0Var.c();
                    while (true) {
                        Unsafe unsafe3 = qb.a;
                        r60Var = this;
                        if (unsafe3.compareAndSwapObject(r60Var, h, objectVolatile, zt0VarC) || unsafe3.getObjectVolatile(r60Var, j) != objectVolatile) {
                            break;
                        }
                        this = r60Var;
                    }
                    this = r60Var;
                } else {
                    r60Var = this;
                    if (objectVolatile != i02Var) {
                        do {
                            unsafe2 = qb.a;
                            if (unsafe2.compareAndSwapObject(r60Var, h, objectVolatile, (Object) null)) {
                                runnable = (Runnable) objectVolatile;
                                unsafe = unsafe2;
                                break loop0;
                            }
                        } while (unsafe2.getObjectVolatile(r60Var, j) == objectVolatile);
                        this = r60Var;
                    }
                }
                unsafe2 = unsafe;
                runnable = null;
                break;
            }
            if (runnable != null) {
                runnable.run();
                return 0L;
            }
            cb cbVar = r60Var.d;
            if (((cbVar == null || cbVar.isEmpty()) ? Long.MAX_VALUE : 0L) != 0) {
                Object objectVolatile2 = unsafe.getObjectVolatile(r60Var, j);
                if (objectVolatile2 != null) {
                    if (objectVolatile2 instanceof zt0) {
                        long longVolatile = unsafe2.getLongVolatile((zt0) objectVolatile2, zt0.f);
                        if (((int) (zt0.HEAD_MASK & longVolatile)) != ((int) ((longVolatile & zt0.TAIL_MASK) >> 30))) {
                            return 0L;
                        }
                    } else if (objectVolatile2 == i02Var) {
                        return hu0.MAX_VALUE;
                    }
                }
                q60 q60Var = (q60) unsafe.getObjectVolatile(r60Var, f);
                if (q60Var != null) {
                    synchronized (q60Var) {
                        p60[] p60VarArr = q60Var.a;
                        p60Var = p60VarArr != null ? p60VarArr[0] : null;
                    }
                    if (p60Var != null) {
                        long jNanoTime = p60Var.nanoTime - System.nanoTime();
                        if (jNanoTime >= 0) {
                            return jNanoTime;
                        }
                    }
                }
                return hu0.MAX_VALUE;
            }
        }
        return 0L;
    }

    public void N(Runnable runnable) {
        O();
        if (!P(runnable)) {
            vw.INSTANCE.N(runnable);
            return;
        }
        Thread threadQ = Q();
        if (Thread.currentThread() != threadQ) {
            LockSupport.unpark(threadQ);
        }
    }

    public final void O() {
        p60 p60VarD;
        q60 q60Var = (q60) qb.a.getObjectVolatile(this, f);
        if (q60Var == null || q60Var.b() == 0) {
            return;
        }
        long jNanoTime = System.nanoTime();
        do {
            synchronized (q60Var) {
                try {
                    p60[] p60VarArr = q60Var.a;
                    p60VarD = null;
                    p60 p60Var = p60VarArr != null ? p60VarArr[0] : null;
                    if (p60Var != null) {
                        if (jNanoTime - p60Var.nanoTime >= 0 ? P(p60Var) : false) {
                            p60VarD = q60Var.d(0);
                        }
                    }
                } catch (Throwable th) {
                    throw th;
                }
            }
        } while (p60VarD != null);
    }

    public final boolean P(Runnable runnable) {
        Unsafe unsafe;
        Unsafe unsafe2;
        Unsafe unsafe3;
        while (true) {
            Unsafe unsafe4 = qb.a;
            long j = h;
            Object objectVolatile = unsafe4.getObjectVolatile(this, j);
            if (unsafe4.getIntVolatile(this, g) == 1) {
                return false;
            }
            if (objectVolatile == null) {
                do {
                    unsafe = qb.a;
                    if (unsafe.compareAndSwapObject(this, h, (Object) null, runnable)) {
                        return true;
                    }
                } while (unsafe.getObjectVolatile(this, j) == null);
            } else if (objectVolatile instanceof zt0) {
                zt0 zt0Var = (zt0) objectVolatile;
                int iA = zt0Var.a(runnable);
                if (iA == 0) {
                    return true;
                }
                if (iA == 1) {
                    zt0 zt0VarC = zt0Var.c();
                    do {
                        unsafe2 = qb.a;
                        if (unsafe2.compareAndSwapObject(this, h, objectVolatile, zt0VarC)) {
                            break;
                        }
                    } while (unsafe2.getObjectVolatile(this, j) == objectVolatile);
                } else if (iA == 2) {
                    return false;
                }
            } else {
                if (objectVolatile == d72.b) {
                    return false;
                }
                zt0 zt0Var2 = new zt0(8, true);
                zt0Var2.a((Runnable) objectVolatile);
                zt0Var2.a(runnable);
                do {
                    unsafe3 = qb.a;
                    if (unsafe3.compareAndSwapObject(this, h, objectVolatile, zt0Var2)) {
                        return true;
                    }
                } while (unsafe3.getObjectVolatile(this, j) == objectVolatile);
            }
        }
    }

    public abstract Thread Q();

    public final boolean R() {
        cb cbVar = this.d;
        if (cbVar != null ? cbVar.isEmpty() : true) {
            Unsafe unsafe = qb.a;
            q60 q60Var = (q60) unsafe.getObjectVolatile(this, f);
            if (q60Var != null && q60Var.b() != 0) {
                return false;
            }
            Object objectVolatile = unsafe.getObjectVolatile(this, h);
            if (objectVolatile != null) {
                if (objectVolatile instanceof zt0) {
                    long longVolatile = unsafe.getLongVolatile((zt0) objectVolatile, zt0.f);
                    return ((int) (zt0.HEAD_MASK & longVolatile)) == ((int) ((longVolatile & zt0.TAIL_MASK) >> 30));
                }
                if (objectVolatile == d72.b) {
                }
            }
            return true;
        }
        return false;
    }

    public void S(long j, p60 p60Var) {
        vw.INSTANCE.T(j, p60Var);
    }

    public final void T(long j, p60 p60Var) {
        r60 r60Var;
        int iH;
        Unsafe unsafe;
        Thread threadQ;
        long j2 = f;
        Unsafe unsafe2 = qb.a;
        if (unsafe2.getIntVolatile(this, g) == 1) {
            r60Var = this;
            iH = 1;
        } else {
            q60 q60Var = (q60) unsafe2.getObjectVolatile(this, j2);
            if (q60Var == null) {
                q60 q60Var2 = new q60();
                q60Var2.timeNow = j;
                while (true) {
                    unsafe = qb.a;
                    r60Var = this;
                    if (unsafe.compareAndSwapObject(r60Var, f, (Object) null, q60Var2) || unsafe.getObjectVolatile(r60Var, j2) != null) {
                        break;
                    } else {
                        this = r60Var;
                    }
                }
                Object objectVolatile = unsafe.getObjectVolatile(r60Var, j2);
                objectVolatile.getClass();
                q60Var = (q60) objectVolatile;
                unsafe2 = unsafe;
            } else {
                r60Var = this;
            }
            iH = p60Var.h(j, q60Var, r60Var);
        }
        if (iH != 0) {
            if (iH == 1) {
                r60Var.S(j, p60Var);
                return;
            } else {
                if (iH == 2) {
                    return;
                }
                my1.k("unexpected result");
                return;
            }
        }
        q60 q60Var3 = (q60) unsafe2.getObjectVolatile(r60Var, j2);
        p60 p60Var2 = null;
        if (q60Var3 != null) {
            synchronized (q60Var3) {
                p60[] p60VarArr = q60Var3.a;
                p60Var2 = p60VarArr != null ? p60VarArr[0] : null;
            }
        }
        if (p60Var2 != p60Var || Thread.currentThread() == (threadQ = r60Var.Q())) {
            return;
        }
        LockSupport.unpark(threadQ);
    }

    @Override // defpackage.at
    public final void dispatch(CoroutineContext coroutineContext, Runnable runnable) {
        N(runnable);
    }

    @Override // defpackage.ux
    public b00 invokeOnTimeout(long j, Runnable runnable, CoroutineContext coroutineContext) {
        return ww.a.invokeOnTimeout(j, runnable, coroutineContext);
    }

    @Override // defpackage.ux
    public final void scheduleResumeAfterDelay(long j, ej ejVar) {
        long j2 = 0;
        if (j > 0) {
            j2 = j >= 9223372036854L ? hu0.MAX_VALUE : 1000000 * j;
        }
        if (j2 < 4611686018427387903L) {
            long jNanoTime = System.nanoTime();
            gj gjVar = (gj) ejVar;
            n60 n60Var = new n60(this, j2 + jNanoTime, gjVar);
            T(jNanoTime, n60Var);
            gjVar.x(new zi(n60Var, (byte) 2));
        }
    }

    @Override // defpackage.m60
    public void shutdown() {
        i02 i02Var;
        Unsafe unsafe;
        p60 p60VarD;
        d22.INSTANCE.getClass();
        d22.a.set(null);
        qb.a.putIntVolatile(this, g, 1);
        i02 i02Var2 = d72.b;
        long j = h;
        loop0: while (true) {
            Object objectVolatile = qb.a.getObjectVolatile(this, j);
            if (objectVolatile == null) {
                while (true) {
                    Unsafe unsafe2 = qb.a;
                    i02Var = i02Var2;
                    if (unsafe2.compareAndSwapObject(this, h, (Object) null, i02Var2)) {
                        break loop0;
                    } else if (unsafe2.getObjectVolatile(this, j) != null) {
                        break;
                    } else {
                        i02Var2 = i02Var;
                    }
                }
                i02Var2 = i02Var;
            } else {
                i02Var = i02Var2;
                if (objectVolatile instanceof zt0) {
                    ((zt0) objectVolatile).b();
                    break;
                }
                if (objectVolatile == i02Var) {
                    break;
                }
                zt0 zt0Var = new zt0(8, true);
                zt0Var.a((Runnable) objectVolatile);
                do {
                    unsafe = qb.a;
                    if (unsafe.compareAndSwapObject(this, h, objectVolatile, zt0Var)) {
                        break loop0;
                    }
                } while (unsafe.getObjectVolatile(this, j) == objectVolatile);
                i02Var2 = i02Var;
            }
        }
        while (L() <= 0) {
        }
        long jNanoTime = System.nanoTime();
        while (true) {
            q60 q60Var = (q60) qb.a.getObjectVolatile(this, f);
            if (q60Var == null) {
                return;
            }
            synchronized (q60Var) {
                p60VarD = q60Var.b() > 0 ? q60Var.d(0) : null;
            }
            if (p60VarD == null) {
                return;
            } else {
                S(jNanoTime, p60VarD);
            }
        }
    }
}
