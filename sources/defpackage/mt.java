package defpackage;

import android.support.v4.media.session.PlaybackStateCompat;
import java.util.concurrent.atomic.AtomicIntegerFieldUpdater;
import java.util.concurrent.atomic.AtomicLongFieldUpdater;
import java.util.concurrent.locks.LockSupport;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class mt extends Thread {
    public static final /* synthetic */ AtomicIntegerFieldUpdater f = AtomicIntegerFieldUpdater.newUpdater(mt.class, "workerCtl$volatile");
    public static final /* synthetic */ long g = qb.a.objectFieldOffset(mt.class.getDeclaredField("workerCtl$volatile"));
    public final oj1 a;
    public long b;
    public long c;
    public int d;
    public final /* synthetic */ ot e;
    private volatile int indexInArray;
    public final ch2 localQueue;
    public boolean mayHaveLocalTasks;
    private volatile Object nextParkedWorker;
    public nt state;
    private volatile /* synthetic */ int workerCtl$volatile;

    public mt(ot otVar, int i) {
        this.e = otVar;
        setDaemon(true);
        setContextClassLoader(ot.class.getClassLoader());
        this.localQueue = new ch2();
        this.a = new oj1();
        this.state = nt.DORMANT;
        this.nextParkedWorker = ot.NOT_IN_STACK;
        int iNanoTime = (int) System.nanoTime();
        this.d = iNanoTime == 0 ? 42 : iNanoTime;
        f(i);
    }

    public final b12 a(boolean z) {
        b12 b12VarE;
        b12 b12VarE2;
        long j;
        Unsafe unsafe;
        nt ntVar = this.state;
        nt ntVar2 = nt.CPU_ACQUIRED;
        ot otVar = this.e;
        b12 b12Var = null;
        if (ntVar != ntVar2) {
            AtomicLongFieldUpdater atomicLongFieldUpdater = ot.a;
            do {
                j = atomicLongFieldUpdater.get(otVar);
                if (((int) ((9223367638808264704L & j) >> 42)) == 0) {
                    ch2 ch2Var = this.localQueue;
                    ch2Var.getClass();
                    long j2 = ch2.f;
                    loop1: while (true) {
                        Unsafe unsafe2 = qb.a;
                        b12 b12Var2 = (b12) unsafe2.getObjectVolatile(ch2Var, j2);
                        if (b12Var2 == null || !b12Var2.taskContext) {
                            int intVolatile = unsafe2.getIntVolatile(ch2Var, ch2.e);
                            int intVolatile2 = unsafe2.getIntVolatile(ch2Var, ch2.g);
                            while (intVolatile != intVolatile2 && qb.a.getIntVolatile(ch2Var, ch2.d) != 0) {
                                intVolatile2--;
                                b12 b12VarD = ch2Var.d(intVolatile2, true);
                                if (b12VarD != null) {
                                    b12Var = b12VarD;
                                    break;
                                }
                            }
                            break;
                        }
                        do {
                            unsafe = qb.a;
                            if (unsafe.compareAndSwapObject(ch2Var, ch2.f, b12Var2, (Object) null)) {
                                b12Var = b12Var2;
                                break loop1;
                            }
                        } while (unsafe.getObjectVolatile(ch2Var, j2) == b12Var2);
                    }
                    if (b12Var != null) {
                        return b12Var;
                    }
                    b12 b12Var3 = (b12) otVar.globalBlockingQueue.d();
                    return b12Var3 == null ? i(1) : b12Var3;
                }
            } while (!ot.a.compareAndSet(otVar, j, j - 4398046511104L));
            this.state = nt.CPU_ACQUIRED;
        }
        if (z) {
            boolean z2 = d(otVar.corePoolSize * 2) == 0;
            if (z2 && (b12VarE2 = e()) != null) {
                return b12VarE2;
            }
            ch2 ch2Var2 = this.localQueue;
            ch2Var2.getClass();
            b12 b12VarC = (b12) qb.a(ch2.f, ch2Var2, null);
            if (b12VarC == null) {
                b12VarC = ch2Var2.c();
            }
            if (b12VarC != null) {
                return b12VarC;
            }
            if (!z2 && (b12VarE = e()) != null) {
                return b12VarE;
            }
        } else {
            b12 b12VarE3 = e();
            if (b12VarE3 != null) {
                return b12VarE3;
            }
        }
        return i(3);
    }

    public final int b() {
        return this.indexInArray;
    }

    public final Object c() {
        return this.nextParkedWorker;
    }

    public final int d(int i) {
        int i2 = this.d;
        int i3 = i2 ^ (i2 << 13);
        int i4 = i3 ^ (i3 >> 17);
        int i5 = i4 ^ (i4 << 5);
        this.d = i5;
        int i6 = i - 1;
        return (i6 & i) == 0 ? i6 & i5 : (Integer.MAX_VALUE & i5) % i;
    }

    public final b12 e() {
        int iD = d(2);
        ot otVar = this.e;
        if (iD == 0) {
            b12 b12Var = (b12) otVar.globalCpuQueue.d();
            return b12Var != null ? b12Var : (b12) otVar.globalBlockingQueue.d();
        }
        b12 b12Var2 = (b12) otVar.globalBlockingQueue.d();
        return b12Var2 != null ? b12Var2 : (b12) otVar.globalCpuQueue.d();
    }

    public final void f(int i) {
        StringBuilder sb = new StringBuilder();
        sb.append(this.e.schedulerName);
        sb.append("-worker-");
        sb.append(i == 0 ? "TERMINATED" : String.valueOf(i));
        setName(sb.toString());
        this.indexInArray = i;
    }

    public final void g(Object obj) {
        this.nextParkedWorker = obj;
    }

    public final boolean h(nt ntVar) {
        nt ntVar2 = this.state;
        boolean z = ntVar2 == nt.CPU_ACQUIRED;
        if (z) {
            ot.a.addAndGet(this.e, 4398046511104L);
        }
        if (ntVar2 != ntVar) {
            this.state = ntVar;
        }
        return z;
    }

    public final b12 i(int i) {
        int i2;
        long j;
        b12 b12VarC;
        long j2;
        long j3;
        Unsafe unsafe;
        AtomicLongFieldUpdater atomicLongFieldUpdater = ot.a;
        ot otVar = this.e;
        int i3 = (int) (atomicLongFieldUpdater.get(otVar) & 2097151);
        b12 b12Var = null;
        if (i3 < 2) {
            return null;
        }
        int iD = d(i3);
        int i4 = 0;
        long jMin = hu0.MAX_VALUE;
        while (i4 < i3) {
            iD++;
            if (iD > i3) {
                iD = 1;
            }
            mt mtVar = (mt) otVar.workers.b(iD);
            if (mtVar == null || mtVar == this) {
                i2 = i3;
            } else {
                ch2 ch2Var = mtVar.localQueue;
                ch2Var.getClass();
                if (i != 3) {
                    boolean z = i == 1;
                    Unsafe unsafe2 = qb.a;
                    j = 0;
                    int intVolatile = unsafe2.getIntVolatile(ch2Var, ch2.e);
                    int intVolatile2 = unsafe2.getIntVolatile(ch2Var, ch2.g);
                    while (true) {
                        if (intVolatile != intVolatile2) {
                            if (z) {
                                i2 = i3;
                                if (qb.a.getIntVolatile(ch2Var, ch2.d) == 0) {
                                }
                            } else {
                                i2 = i3;
                            }
                            int i5 = intVolatile + 1;
                            b12 b12VarD = ch2Var.d(intVolatile, z);
                            if (b12VarD != null) {
                                b12VarC = b12VarD;
                                break;
                            }
                            intVolatile = i5;
                            i3 = i2;
                        } else {
                            i2 = i3;
                        }
                        b12VarC = b12Var;
                        break;
                    }
                } else {
                    b12VarC = ch2Var.c();
                    i2 = i3;
                    j = 0;
                }
                oj1 oj1Var = this.a;
                if (b12VarC == null) {
                    j2 = -1;
                    long j4 = ch2.f;
                    while (true) {
                        b12 b12Var2 = (b12) qb.a.getObjectVolatile(ch2Var, j4);
                        if (b12Var2 != null) {
                            if (((b12Var2.taskContext ? 1 : 2) & i) != 0) {
                                ((p21) f12.schedulerTimeSource).getClass();
                                ch2 ch2Var2 = ch2Var;
                                long jNanoTime = System.nanoTime() - b12Var2.submissionTime;
                                long j5 = f12.WORK_STEALING_TIME_RESOLUTION_NS;
                                if (jNanoTime < j5) {
                                    j3 = j5 - jNanoTime;
                                    break;
                                }
                                do {
                                    unsafe = qb.a;
                                    if (unsafe.compareAndSwapObject(ch2Var2, ch2.f, b12Var2, (Object) null)) {
                                        oj1Var.element = b12Var2;
                                        j3 = -1;
                                        break;
                                    }
                                } while (unsafe.getObjectVolatile(ch2Var2, j4) == b12Var2);
                                ch2Var = ch2Var2;
                            }
                        }
                        j3 = -2;
                        break;
                    }
                } else {
                    oj1Var.element = b12VarC;
                    j3 = -1;
                    j2 = -1;
                }
                if (j3 == j2) {
                    b12 b12Var3 = (b12) oj1Var.element;
                    oj1Var.element = null;
                    return b12Var3;
                }
                if (j3 > j) {
                    jMin = Math.min(jMin, j3);
                }
            }
            i4++;
            i3 = i2;
            b12Var = null;
        }
        if (jMin == hu0.MAX_VALUE) {
            jMin = 0;
        }
        this.c = jMin;
        return null;
    }

    @Override // java.lang.Thread, java.lang.Runnable
    public final void run() {
        loop0: while (true) {
            boolean z = false;
            while (true) {
                if (!this.e.isTerminated()) {
                    nt ntVar = this.state;
                    nt ntVar2 = nt.TERMINATED;
                    if (ntVar == ntVar2) {
                        break loop0;
                    }
                    b12 b12VarA = a(this.mayHaveLocalTasks);
                    long j = 0;
                    if (b12VarA != null) {
                        this.c = 0L;
                        ot otVar = this.e;
                        this.b = 0L;
                        if (this.state == nt.PARKING) {
                            this.state = nt.BLOCKING;
                        }
                        if (!b12VarA.taskContext) {
                            try {
                                b12VarA.run();
                                break;
                            } catch (Throwable th) {
                                Thread threadCurrentThread = Thread.currentThread();
                                threadCurrentThread.getUncaughtExceptionHandler().uncaughtException(threadCurrentThread, th);
                                break;
                            }
                        }
                        if (h(nt.BLOCKING) && !otVar.q() && !otVar.m(qb.a.getLongVolatile(otVar, ot.c))) {
                            otVar.q();
                        }
                        try {
                            b12VarA.run();
                        } catch (Throwable th2) {
                            Thread threadCurrentThread2 = Thread.currentThread();
                            threadCurrentThread2.getUncaughtExceptionHandler().uncaughtException(threadCurrentThread2, th2);
                        }
                        ot.a.addAndGet(otVar, -2097152L);
                        if (this.state == ntVar2) {
                            break;
                        }
                        this.state = nt.DORMANT;
                        break;
                    }
                    this.mayHaveLocalTasks = false;
                    if (this.c == 0) {
                        Object obj = this.nextParkedWorker;
                        i02 i02Var = ot.NOT_IN_STACK;
                        if (obj != i02Var) {
                            qb.a.putIntVolatile(this, g, -1);
                            while (this.nextParkedWorker != ot.NOT_IN_STACK) {
                                Unsafe unsafe = qb.a;
                                long j2 = g;
                                if (unsafe.getIntVolatile(this, j2) != -1 || this.e.isTerminated()) {
                                    break;
                                }
                                nt ntVar3 = this.state;
                                nt ntVar4 = nt.TERMINATED;
                                if (ntVar3 == ntVar4) {
                                    break;
                                }
                                h(nt.PARKING);
                                Thread.interrupted();
                                if (this.b == j) {
                                    this.b = System.nanoTime() + this.e.idleWorkerKeepAliveNs;
                                }
                                LockSupport.parkNanos(this.e.idleWorkerKeepAliveNs);
                                if (System.nanoTime() - this.b >= j) {
                                    this.b = j;
                                    ot otVar2 = this.e;
                                    synchronized (otVar2.workers) {
                                        try {
                                            if (!otVar2.isTerminated()) {
                                                AtomicLongFieldUpdater atomicLongFieldUpdater = ot.a;
                                                if (((int) (atomicLongFieldUpdater.get(otVar2) & 2097151)) > otVar2.corePoolSize && unsafe.compareAndSwapInt(this, j2, -1, 1)) {
                                                    int i = this.indexInArray;
                                                    f(0);
                                                    otVar2.l(this, i, 0);
                                                    int andDecrement = (int) (atomicLongFieldUpdater.getAndDecrement(otVar2) & 2097151);
                                                    if (andDecrement != i) {
                                                        Object objB = otVar2.workers.b(andDecrement);
                                                        objB.getClass();
                                                        mt mtVar = (mt) objB;
                                                        otVar2.workers.c(i, mtVar);
                                                        mtVar.f(i);
                                                        otVar2.l(mtVar, andDecrement, i);
                                                    }
                                                    otVar2.workers.c(andDecrement, null);
                                                    this.state = ntVar4;
                                                }
                                            }
                                        } catch (Throwable th3) {
                                            throw th3;
                                        }
                                    }
                                }
                                j = 0;
                            }
                        } else {
                            ot otVar3 = this.e;
                            if (this.nextParkedWorker == i02Var) {
                                while (true) {
                                    Unsafe unsafe2 = qb.a;
                                    long j3 = ot.d;
                                    long longVolatile = unsafe2.getLongVolatile(otVar3, j3);
                                    long j4 = (longVolatile + PlaybackStateCompat.ACTION_SET_SHUFFLE_MODE) & (-2097152);
                                    int i2 = this.indexInArray;
                                    this.nextParkedWorker = otVar3.workers.b((int) (longVolatile & 2097151));
                                    ot otVar4 = otVar3;
                                    if (unsafe2.compareAndSwapLong(otVar4, j3, longVolatile, j4 | ((long) i2))) {
                                        break;
                                    } else {
                                        otVar3 = otVar4;
                                    }
                                }
                            }
                        }
                    } else {
                        if (z) {
                            h(nt.PARKING);
                            Thread.interrupted();
                            LockSupport.parkNanos(this.c);
                            this.c = 0L;
                            break;
                        }
                        z = true;
                    }
                } else {
                    break loop0;
                }
            }
        }
        h(nt.TERMINATED);
    }
}
