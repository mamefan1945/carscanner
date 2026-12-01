package defpackage;

import java.util.concurrent.RejectedExecutionException;
import java.util.concurrent.TimeUnit;
import java.util.concurrent.locks.LockSupport;
import kotlin.coroutines.CoroutineContext;
import sun.misc.Unsafe;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class vw extends r60 implements Runnable {
    public static final vw INSTANCE;
    public static final String THREAD_NAME = "kotlinx.coroutines.DefaultExecutor";
    private static volatile Thread _thread;
    private static volatile int debugStatus;
    public static final long j;

    static {
        Long l;
        vw vwVar = new vw();
        INSTANCE = vwVar;
        vwVar.K(false);
        try {
            l = Long.getLong("kotlinx.coroutines.DefaultExecutor.keepAlive", 1000L);
        } catch (SecurityException unused) {
            l = 1000L;
        }
        j = TimeUnit.MILLISECONDS.toNanos(l.longValue());
    }

    @Override // defpackage.r60
    public final void N(Runnable runnable) {
        if (debugStatus == 4) {
            throw new RejectedExecutionException("DefaultExecutor was shut down. This error indicates that Dispatchers.shutdown() was invoked prior to completion of exiting coroutines, leaving coroutines in incomplete state. Please refer to Dispatchers.shutdown documentation for more details");
        }
        super.N(runnable);
    }

    @Override // defpackage.r60
    public final Thread Q() {
        Thread thread;
        Thread thread2 = _thread;
        if (thread2 != null) {
            return thread2;
        }
        synchronized (this) {
            thread = _thread;
            if (thread == null) {
                thread = new Thread(this, THREAD_NAME);
                _thread = thread;
                thread.setContextClassLoader(INSTANCE.getClass().getClassLoader());
                thread.setDaemon(true);
                thread.start();
            }
        }
        return thread;
    }

    @Override // defpackage.r60
    public final void S(long j2, p60 p60Var) {
        throw new RejectedExecutionException("DefaultExecutor was shut down. This error indicates that Dispatchers.shutdown() was invoked prior to completion of exiting coroutines, leaving coroutines in incomplete state. Please refer to Dispatchers.shutdown documentation for more details");
    }

    public final synchronized void U() {
        int i = debugStatus;
        if (i == 2 || i == 3) {
            debugStatus = 3;
            Unsafe unsafe = qb.a;
            unsafe.putObjectVolatile(this, r60.h, (Object) null);
            unsafe.putObjectVolatile(this, r60.f, (Object) null);
            notifyAll();
        }
    }

    @Override // defpackage.r60, defpackage.ux
    public final b00 invokeOnTimeout(long j2, Runnable runnable, CoroutineContext coroutineContext) {
        long j3 = 0;
        if (j2 > 0) {
            j3 = j2 >= 9223372036854L ? hu0.MAX_VALUE : 1000000 * j2;
        }
        if (j3 >= 4611686018427387903L) {
            return a71.INSTANCE;
        }
        long jNanoTime = System.nanoTime();
        o60 o60Var = new o60(runnable, j3 + jNanoTime);
        T(jNanoTime, o60Var);
        return o60Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        d22.INSTANCE.getClass();
        d22.a.set(this);
        try {
            synchronized (this) {
                int i = debugStatus;
                if (i == 2 || i == 3) {
                    _thread = null;
                    U();
                    if (R()) {
                        return;
                    }
                    Q();
                    return;
                }
                debugStatus = 1;
                notifyAll();
                long j2 = Long.MAX_VALUE;
                while (true) {
                    Thread.interrupted();
                    long jL = L();
                    if (jL == hu0.MAX_VALUE) {
                        long jNanoTime = System.nanoTime();
                        if (j2 == hu0.MAX_VALUE) {
                            j2 = j + jNanoTime;
                        }
                        long j3 = j2 - jNanoTime;
                        if (j3 <= 0) {
                            _thread = null;
                            U();
                            if (R()) {
                                return;
                            }
                            Q();
                            return;
                        }
                        if (jL > j3) {
                            jL = j3;
                        }
                    } else {
                        j2 = Long.MAX_VALUE;
                    }
                    if (jL > 0) {
                        int i2 = debugStatus;
                        if (i2 == 2 || i2 == 3) {
                            _thread = null;
                            U();
                            if (R()) {
                                return;
                            }
                            Q();
                            return;
                        }
                        LockSupport.parkNanos(this, jL);
                    }
                }
            }
        } catch (Throwable th) {
            _thread = null;
            U();
            if (!R()) {
                Q();
            }
            throw th;
        }
    }

    @Override // defpackage.r60, defpackage.m60
    public final void shutdown() {
        debugStatus = 4;
        super.shutdown();
    }

    @Override // defpackage.at
    public final String toString() {
        return "DefaultExecutor";
    }
}
