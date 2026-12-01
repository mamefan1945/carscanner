package defpackage;

import java.util.concurrent.atomic.AtomicIntegerFieldUpdater;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class as0 extends at implements ux {
    public static final /* synthetic */ AtomicIntegerFieldUpdater g = AtomicIntegerFieldUpdater.newUpdater(as0.class, "runningWorkers$volatile");
    public static final /* synthetic */ long h = qb.a.objectFieldOffset(as0.class.getDeclaredField("runningWorkers$volatile"));
    public final /* synthetic */ ux b;
    public final at c;
    public final int d;
    public final wt0 e;
    public final Object f;
    private volatile /* synthetic */ int runningWorkers$volatile;

    /* JADX WARN: Multi-variable type inference failed */
    public as0(at atVar, int i) {
        ux uxVar = atVar instanceof ux ? (ux) atVar : null;
        this.b = uxVar == null ? ww.a : uxVar;
        this.c = atVar;
        this.d = i;
        this.e = new wt0();
        this.f = new Object();
    }

    @Override // defpackage.at
    public final void F(CoroutineContext coroutineContext, Runnable runnable) {
        Runnable runnableI;
        this.e.a(runnable);
        if (qb.a.getIntVolatile(this, h) >= this.d || !J() || (runnableI = I()) == null) {
            return;
        }
        try {
            this.c.F(this, new w23(this, runnableI, (byte) 9, false));
        } catch (Throwable th) {
            g.decrementAndGet(this);
            throw th;
        }
    }

    @Override // defpackage.at
    public final at H(int i) {
        uy1.b(1);
        return 1 >= this.d ? this : super.H(1);
    }

    public final Runnable I() {
        while (true) {
            Runnable runnable = (Runnable) this.e.d();
            if (runnable != null) {
                return runnable;
            }
            synchronized (this.f) {
                AtomicIntegerFieldUpdater atomicIntegerFieldUpdater = g;
                atomicIntegerFieldUpdater.decrementAndGet(this);
                if (this.e.c() == 0) {
                    return null;
                }
                atomicIntegerFieldUpdater.incrementAndGet(this);
            }
        }
    }

    public final boolean J() {
        synchronized (this.f) {
            AtomicIntegerFieldUpdater atomicIntegerFieldUpdater = g;
            if (qb.a.getIntVolatile(this, h) >= this.d) {
                return false;
            }
            atomicIntegerFieldUpdater.incrementAndGet(this);
            return true;
        }
    }

    @Override // defpackage.at
    public final void dispatch(CoroutineContext coroutineContext, Runnable runnable) {
        Runnable runnableI;
        this.e.a(runnable);
        if (qb.a.getIntVolatile(this, h) >= this.d || !J() || (runnableI = I()) == null) {
            return;
        }
        try {
            pz.b(this.c, this, new w23(this, runnableI, (byte) 9, false));
        } catch (Throwable th) {
            g.decrementAndGet(this);
            throw th;
        }
    }

    @Override // defpackage.ux
    public final b00 invokeOnTimeout(long j, Runnable runnable, CoroutineContext coroutineContext) {
        return this.b.invokeOnTimeout(j, runnable, coroutineContext);
    }

    @Override // defpackage.ux
    public final void scheduleResumeAfterDelay(long j, ej ejVar) {
        this.b.scheduleResumeAfterDelay(j, ejVar);
    }

    @Override // defpackage.at
    public final String toString() {
        return this.c + ".limitedParallelism(" + this.d + ')';
    }
}
