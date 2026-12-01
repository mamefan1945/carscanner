package defpackage;

import java.lang.reflect.Method;
import java.util.concurrent.CancellationException;
import java.util.concurrent.Executor;
import java.util.concurrent.ExecutorService;
import java.util.concurrent.RejectedExecutionException;
import java.util.concurrent.ScheduledExecutorService;
import java.util.concurrent.ScheduledFuture;
import java.util.concurrent.ScheduledThreadPoolExecutor;
import java.util.concurrent.TimeUnit;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class g70 extends f70 implements ux {
    public final Executor b;

    public g70(Executor executor) {
        Method method;
        this.b = executor;
        Method method2 = nq.a;
        try {
            ScheduledThreadPoolExecutor scheduledThreadPoolExecutor = executor instanceof ScheduledThreadPoolExecutor ? (ScheduledThreadPoolExecutor) executor : null;
            if (scheduledThreadPoolExecutor != null && (method = nq.a) != null) {
                method.invoke(scheduledThreadPoolExecutor, Boolean.TRUE);
            }
        } catch (Throwable unused) {
        }
    }

    @Override // defpackage.f70
    public final Executor I() {
        return this.b;
    }

    @Override // java.io.Closeable, java.lang.AutoCloseable
    public final void close() {
        Executor executor = this.b;
        ExecutorService executorService = executor instanceof ExecutorService ? (ExecutorService) executor : null;
        if (executorService != null) {
            executorService.shutdown();
        }
    }

    @Override // defpackage.at
    public final void dispatch(CoroutineContext coroutineContext, Runnable runnable) {
        try {
            this.b.execute(runnable);
        } catch (RejectedExecutionException e) {
            CancellationException cancellationException = new CancellationException("The task was rejected");
            cancellationException.initCause(e);
            fn0 fn0Var = (fn0) coroutineContext.get(fn0.Key);
            if (fn0Var != null) {
                fn0Var.c(cancellationException);
            }
            uz uzVar = uz.INSTANCE;
            ax.INSTANCE.dispatch(coroutineContext, runnable);
        }
    }

    public final boolean equals(Object obj) {
        return (obj instanceof g70) && ((g70) obj).b == this.b;
    }

    public final int hashCode() {
        return System.identityHashCode(this.b);
    }

    @Override // defpackage.ux
    public final b00 invokeOnTimeout(long j, Runnable runnable, CoroutineContext coroutineContext) {
        Executor executor = this.b;
        ScheduledFuture<?> scheduledFutureSchedule = null;
        ScheduledExecutorService scheduledExecutorService = executor instanceof ScheduledExecutorService ? (ScheduledExecutorService) executor : null;
        if (scheduledExecutorService != null) {
            try {
                scheduledFutureSchedule = scheduledExecutorService.schedule(runnable, j, TimeUnit.MILLISECONDS);
            } catch (RejectedExecutionException e) {
                CancellationException cancellationException = new CancellationException("The task was rejected");
                cancellationException.initCause(e);
                fn0 fn0Var = (fn0) coroutineContext.get(fn0.Key);
                if (fn0Var != null) {
                    fn0Var.c(cancellationException);
                }
            }
        }
        return scheduledFutureSchedule != null ? new a00(scheduledFutureSchedule) : vw.INSTANCE.invokeOnTimeout(j, runnable, coroutineContext);
    }

    @Override // defpackage.ux
    public final void scheduleResumeAfterDelay(long j, ej ejVar) {
        Executor executor = this.b;
        ScheduledFuture<?> scheduledFutureSchedule = null;
        ScheduledExecutorService scheduledExecutorService = executor instanceof ScheduledExecutorService ? (ScheduledExecutorService) executor : null;
        if (scheduledExecutorService != null) {
            gj gjVar = (gj) ejVar;
            w23 w23Var = new w23((Object) this, (Object) gjVar, (byte) 12);
            CoroutineContext coroutineContext = gjVar.b;
            try {
                scheduledFutureSchedule = scheduledExecutorService.schedule(w23Var, j, TimeUnit.MILLISECONDS);
            } catch (RejectedExecutionException e) {
                CancellationException cancellationException = new CancellationException("The task was rejected");
                cancellationException.initCause(e);
                fn0 fn0Var = (fn0) coroutineContext.get(fn0.Key);
                if (fn0Var != null) {
                    fn0Var.c(cancellationException);
                }
            }
        }
        if (scheduledFutureSchedule != null) {
            ((gj) ejVar).x(new zi(scheduledFutureSchedule, (byte) 0));
        } else {
            vw.INSTANCE.scheduleResumeAfterDelay(j, ejVar);
        }
    }

    @Override // defpackage.at
    public final String toString() {
        return this.b.toString();
    }
}
