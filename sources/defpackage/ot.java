package defpackage;

import android.support.v4.media.session.PlaybackStateCompat;
import java.io.Closeable;
import java.util.ArrayList;
import java.util.concurrent.Executor;
import java.util.concurrent.RejectedExecutionException;
import java.util.concurrent.atomic.AtomicLongFieldUpdater;
import java.util.concurrent.locks.LockSupport;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ot implements Executor, Closeable {
    public static final kt Companion = new kt();
    public static final int MAX_SUPPORTED_POOL_SIZE = 2097150;
    public static final int MIN_SUPPORTED_POOL_SIZE = 1;
    public static final i02 NOT_IN_STACK;
    public static final /* synthetic */ AtomicLongFieldUpdater a;
    public static final /* synthetic */ long b;
    public static final /* synthetic */ long c;
    public static final /* synthetic */ long d;
    private volatile /* synthetic */ int _isTerminated$volatile;
    private volatile /* synthetic */ long controlState$volatile;
    public final int corePoolSize;
    public final sg0 globalBlockingQueue;
    public final sg0 globalCpuQueue;
    public final long idleWorkerKeepAliveNs;
    public final int maxPoolSize;
    private volatile /* synthetic */ long parkedWorkersStack$volatile;
    public final String schedulerName;
    public final zk1 workers;

    static {
        Unsafe unsafe = qb.a;
        d = unsafe.objectFieldOffset(ot.class.getDeclaredField("parkedWorkersStack$volatile"));
        a = AtomicLongFieldUpdater.newUpdater(ot.class, "controlState$volatile");
        c = unsafe.objectFieldOffset(ot.class.getDeclaredField("controlState$volatile"));
        b = unsafe.objectFieldOffset(ot.class.getDeclaredField("_isTerminated$volatile"));
        NOT_IN_STACK = new i02("NOT_IN_STACK");
    }

    public ot(int i, int i2, long j, String str) {
        this.corePoolSize = i;
        this.maxPoolSize = i2;
        this.idleWorkerKeepAliveNs = j;
        this.schedulerName = str;
        if (i < 1) {
            p5.i(b2.k(i, "Core pool size ", " should be at least 1"));
            throw null;
        }
        if (i2 < i) {
            p5.i(b2.l(i2, "Max pool size ", " should be greater than or equals to core pool size ", i));
            throw null;
        }
        if (i2 > 2097150) {
            p5.i(b2.k(i2, "Max pool size ", " should not exceed maximal supported number of threads 2097150"));
            throw null;
        }
        if (j <= 0) {
            throw new IllegalArgumentException(("Idle worker keep alive time " + j + " must be positive").toString());
        }
        this.globalCpuQueue = new sg0();
        this.globalBlockingQueue = new sg0();
        this.workers = new zk1((i + 1) * 2);
        this.controlState$volatile = ((long) i) << 42;
    }

    public static /* synthetic */ void i(ot otVar, Runnable runnable, int i) {
        otVar.c(runnable, false, (i & 4) == 0);
    }

    public final int a() {
        synchronized (this.workers) {
            try {
                if (isTerminated()) {
                    return -1;
                }
                AtomicLongFieldUpdater atomicLongFieldUpdater = a;
                Unsafe unsafe = qb.a;
                long j = c;
                long longVolatile = unsafe.getLongVolatile(this, j);
                int i = (int) (longVolatile & 2097151);
                int i2 = i - ((int) ((longVolatile & 4398044413952L) >> 21));
                if (i2 < 0) {
                    i2 = 0;
                }
                if (i2 >= this.corePoolSize) {
                    return 0;
                }
                if (i >= this.maxPoolSize) {
                    return 0;
                }
                int longVolatile2 = ((int) (unsafe.getLongVolatile(this, j) & 2097151)) + 1;
                if (longVolatile2 <= 0 || this.workers.b(longVolatile2) != null) {
                    throw new IllegalArgumentException("Failed requirement.");
                }
                mt mtVar = new mt(this, longVolatile2);
                this.workers.c(longVolatile2, mtVar);
                if (longVolatile2 != ((int) (2097151 & atomicLongFieldUpdater.incrementAndGet(this)))) {
                    throw new IllegalArgumentException("Failed requirement.");
                }
                int i3 = i2 + 1;
                mtVar.start();
                return i3;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public final void c(Runnable runnable, boolean z, boolean z2) {
        b12 d12Var;
        nt ntVar;
        ((p21) f12.schedulerTimeSource).getClass();
        long jNanoTime = System.nanoTime();
        if (runnable instanceof b12) {
            d12Var = (b12) runnable;
            d12Var.submissionTime = jNanoTime;
            d12Var.taskContext = z;
        } else {
            d12Var = new d12(runnable, jNanoTime, z);
        }
        boolean z3 = d12Var.taskContext;
        long jAddAndGet = z3 ? a.addAndGet(this, PlaybackStateCompat.ACTION_SET_SHUFFLE_MODE) : 0L;
        Thread threadCurrentThread = Thread.currentThread();
        mt mtVar = threadCurrentThread instanceof mt ? (mt) threadCurrentThread : null;
        if (mtVar == null || mtVar.e != this) {
            mtVar = null;
        }
        if (mtVar != null && (ntVar = mtVar.state) != nt.TERMINATED && (d12Var.taskContext || ntVar != nt.BLOCKING)) {
            mtVar.mayHaveLocalTasks = true;
            ch2 ch2Var = mtVar.localQueue;
            if (z2) {
                d12Var = ch2Var.a(d12Var);
            } else {
                ch2Var.getClass();
                b12 b12Var = (b12) qb.a(ch2.f, ch2Var, d12Var);
                d12Var = b12Var == null ? null : ch2Var.a(b12Var);
            }
        }
        if (d12Var != null) {
            if (!(d12Var.taskContext ? this.globalBlockingQueue.a(d12Var) : this.globalCpuQueue.a(d12Var))) {
                throw new RejectedExecutionException(b2.s(new StringBuilder(), this.schedulerName, " was terminated"));
            }
        }
        if (z3) {
            if (q() || m(jAddAndGet)) {
                return;
            }
            q();
            return;
        }
        if (q() || m(qb.a.getLongVolatile(this, c))) {
            return;
        }
        q();
    }

    /* JADX WARN: Code duplicated, block: B:39:0x008a  */
    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() throws InterruptedException {
        int longVolatile;
        b12 b12VarA;
        Unsafe unsafe = qb.a;
        if (unsafe.compareAndSwapInt(this, b, 0, 1)) {
            Thread threadCurrentThread = Thread.currentThread();
            mt mtVar = threadCurrentThread instanceof mt ? (mt) threadCurrentThread : null;
            if (mtVar == null || mtVar.e != this) {
                mtVar = null;
            }
            synchronized (this.workers) {
                longVolatile = (int) (unsafe.getLongVolatile(this, c) & 2097151);
            }
            if (1 <= longVolatile) {
                int i = 1;
                while (true) {
                    Object objB = this.workers.b(i);
                    objB.getClass();
                    mt mtVar2 = (mt) objB;
                    if (mtVar2 != mtVar) {
                        while (mtVar2.getState() != Thread.State.TERMINATED) {
                            LockSupport.unpark(mtVar2);
                            mtVar2.join(10000L);
                        }
                        ch2 ch2Var = mtVar2.localQueue;
                        sg0 sg0Var = this.globalBlockingQueue;
                        ch2Var.getClass();
                        b12 b12Var = (b12) qb.a(ch2.f, ch2Var, null);
                        if (b12Var != null) {
                            sg0Var.a(b12Var);
                        }
                        while (true) {
                            b12 b12VarC = ch2Var.c();
                            if (b12VarC == null) {
                                break;
                            } else {
                                sg0Var.a(b12VarC);
                            }
                        }
                    }
                    if (i == longVolatile) {
                        break;
                    } else {
                        i++;
                    }
                }
            }
            this.globalBlockingQueue.b();
            this.globalCpuQueue.b();
            while (true) {
                if (mtVar != null) {
                    b12VarA = mtVar.a(true);
                    if (b12VarA == null) {
                        b12VarA = (b12) this.globalCpuQueue.d();
                        if (b12VarA == null) {
                            break;
                            break;
                        }
                    }
                } else {
                    b12VarA = (b12) this.globalCpuQueue.d();
                    if (b12VarA == null && (b12VarA = (b12) this.globalBlockingQueue.d()) == null) {
                        break;
                    }
                }
                try {
                    b12VarA.run();
                } catch (Throwable th) {
                    Thread threadCurrentThread2 = Thread.currentThread();
                    threadCurrentThread2.getUncaughtExceptionHandler().uncaughtException(threadCurrentThread2, th);
                }
            }
            if (mtVar != null) {
                mtVar.h(nt.TERMINATED);
            }
            Unsafe unsafe2 = qb.a;
            unsafe2.putLongVolatile(this, d, 0L);
            unsafe2.putLongVolatile(this, c, 0L);
        }
    }

    @Override // java.util.concurrent.Executor
    public final void execute(Runnable runnable) {
        i(this, runnable, 6);
    }

    public final boolean isTerminated() {
        return qb.a.getIntVolatile(this, b) == 1;
    }

    public final void l(mt mtVar, int i, int i2) {
        while (true) {
            long longVolatile = qb.a.getLongVolatile(this, d);
            int i3 = (int) (2097151 & longVolatile);
            long j = (PlaybackStateCompat.ACTION_SET_SHUFFLE_MODE + longVolatile) & (-2097152);
            if (i3 == i) {
                if (i2 == 0) {
                    Object objC = mtVar.c();
                    while (true) {
                        if (objC == NOT_IN_STACK) {
                            i3 = -1;
                            break;
                        }
                        if (objC == null) {
                            i3 = 0;
                            break;
                        }
                        mt mtVar2 = (mt) objC;
                        int iB = mtVar2.b();
                        if (iB != 0) {
                            i3 = iB;
                            break;
                        }
                        objC = mtVar2.c();
                    }
                } else {
                    i3 = i2;
                }
            }
            if (i3 >= 0) {
                ot otVar = this;
                if (qb.a.compareAndSwapLong(otVar, d, longVolatile, j | ((long) i3))) {
                    return;
                } else {
                    this = otVar;
                }
            }
        }
    }

    public final boolean m(long j) {
        int i = ((int) (2097151 & j)) - ((int) ((j & 4398044413952L) >> 21));
        if (i < 0) {
            i = 0;
        }
        if (i < this.corePoolSize) {
            int iA = a();
            if (iA == 1 && this.corePoolSize > 1) {
                a();
            }
            if (iA > 0) {
                return true;
            }
        }
        return false;
    }

    public final boolean q() {
        ot otVar;
        i02 i02Var;
        int iB;
        while (true) {
            Unsafe unsafe = qb.a;
            long j = d;
            long longVolatile = unsafe.getLongVolatile(this, j);
            mt mtVar = (mt) this.workers.b((int) (2097151 & longVolatile));
            if (mtVar == null) {
                mtVar = null;
                otVar = this;
            } else {
                long j2 = (PlaybackStateCompat.ACTION_SET_SHUFFLE_MODE + longVolatile) & (-2097152);
                Object objC = mtVar.c();
                while (true) {
                    i02Var = NOT_IN_STACK;
                    if (objC == i02Var) {
                        iB = -1;
                        break;
                    }
                    if (objC == null) {
                        iB = 0;
                        break;
                    }
                    mt mtVar2 = (mt) objC;
                    iB = mtVar2.b();
                    if (iB != 0) {
                        break;
                    }
                    objC = mtVar2.c();
                    unsafe = unsafe;
                    this = this;
                }
                if (iB >= 0) {
                    ot otVar2 = this;
                    boolean zCompareAndSwapLong = unsafe.compareAndSwapLong(otVar2, j, longVolatile, j2 | ((long) iB));
                    otVar = otVar2;
                    if (zCompareAndSwapLong) {
                        mtVar.g(i02Var);
                    }
                    this = otVar;
                } else {
                    continue;
                }
            }
            if (mtVar == null) {
                return false;
            }
            if (mt.f.compareAndSet(mtVar, -1, 0)) {
                LockSupport.unpark(mtVar);
                return true;
            }
            this = otVar;
        }
    }

    public final String toString() {
        ArrayList arrayList = new ArrayList();
        int iA = this.workers.a();
        int i = 0;
        int i2 = 0;
        int i3 = 0;
        int i4 = 0;
        int i5 = 0;
        for (int i6 = 1; i6 < iA; i6++) {
            mt mtVar = (mt) this.workers.b(i6);
            if (mtVar != null) {
                ch2 ch2Var = mtVar.localQueue;
                ch2Var.getClass();
                Object objectVolatile = qb.a.getObjectVolatile(ch2Var, ch2.f);
                int iB = ch2Var.b();
                if (objectVolatile != null) {
                    iB++;
                }
                int i7 = lt.$EnumSwitchMapping$0[mtVar.state.ordinal()];
                if (i7 == 1) {
                    i3++;
                } else if (i7 == 2) {
                    i2++;
                    StringBuilder sb = new StringBuilder();
                    sb.append(iB);
                    sb.append('b');
                    arrayList.add(sb.toString());
                } else if (i7 == 3) {
                    i++;
                    StringBuilder sb2 = new StringBuilder();
                    sb2.append(iB);
                    sb2.append('c');
                    arrayList.add(sb2.toString());
                } else if (i7 == 4) {
                    i4++;
                    if (iB > 0) {
                        StringBuilder sb3 = new StringBuilder();
                        sb3.append(iB);
                        sb3.append('d');
                        arrayList.add(sb3.toString());
                    }
                } else {
                    if (i7 != 5) {
                        throw new tp();
                    }
                    i5++;
                }
            }
        }
        long longVolatile = qb.a.getLongVolatile(this, c);
        return this.schedulerName + '@' + gw.f(this) + "[Pool Size {core = " + this.corePoolSize + ", max = " + this.maxPoolSize + "}, Worker States {CPU = " + i + ", blocking = " + i2 + ", parked = " + i3 + ", dormant = " + i4 + ", terminated = " + i5 + "}, running workers queues = " + arrayList + ", global CPU queue size = " + this.globalCpuQueue.c() + ", global blocking queue size = " + this.globalBlockingQueue.c() + ", Control State {created workers= " + ((int) (2097151 & longVolatile)) + ", blocking tasks = " + ((int) ((4398044413952L & longVolatile) >> 21)) + ", CPUs acquired = " + (this.corePoolSize - ((int) ((9223367638808264704L & longVolatile) >> 42))) + "}]";
    }
}
