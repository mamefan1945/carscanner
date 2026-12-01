package defpackage;

import androidx.concurrent.futures.ResolvableFuture;
import androidx.concurrent.futures.SuspendToFutureAdapter;
import com.google.common.util.concurrent.ListenableFuture;
import java.lang.reflect.InvocationTargetException;
import java.util.concurrent.CancellationException;
import java.util.concurrent.Executor;
import java.util.concurrent.TimeUnit;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c02 implements ListenableFuture, Continuation {
    public final tx a;
    public final ResolvableFuture b = ResolvableFuture.create();

    public c02(tx txVar) {
        this.a = txVar;
    }

    @Override // com.google.common.util.concurrent.ListenableFuture
    public final void addListener(Runnable runnable, Executor executor) {
        this.b.addListener(runnable, executor);
    }

    @Override // java.util.concurrent.Future
    public final boolean cancel(boolean z) throws IllegalAccessException, InvocationTargetException {
        boolean zCancel = this.b.cancel(z);
        if (zCancel) {
            int i = dn0.a;
            this.a.c(null);
        }
        return zCancel;
    }

    @Override // java.util.concurrent.Future
    public final Object get() {
        return this.b.get();
    }

    @Override // kotlin.coroutines.Continuation
    public final CoroutineContext getContext() {
        return SuspendToFutureAdapter.b;
    }

    @Override // java.util.concurrent.Future
    public final boolean isCancelled() {
        return this.b.isCancelled();
    }

    @Override // java.util.concurrent.Future
    public final boolean isDone() {
        return this.b.isDone();
    }

    @Override // kotlin.coroutines.Continuation
    public final void resumeWith(Object obj) {
        Throwable thA = sl1.a(obj);
        ResolvableFuture resolvableFuture = this.b;
        if (thA == null) {
            resolvableFuture.set(obj);
        } else if (thA instanceof CancellationException) {
            resolvableFuture.cancel(false);
        } else {
            resolvableFuture.setException(thA);
        }
    }

    @Override // java.util.concurrent.Future
    public final Object get(long j, TimeUnit timeUnit) {
        return this.b.get(j, timeUnit);
    }
}
