package androidx.work;

import android.content.Context;
import com.google.common.util.concurrent.ListenableFuture;
import defpackage.at;
import defpackage.dc;
import defpackage.hn0;
import defpackage.im0;
import defpackage.in0;
import defpackage.qt;
import defpackage.ut;
import defpackage.w82;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.f;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class CoroutineWorker extends ListenableWorker {
    public final WorkerParameters e;
    public final ut f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public CoroutineWorker(Context context, WorkerParameters workerParameters) {
        super(context, workerParameters);
        context.getClass();
        workerParameters.getClass();
        this.e = workerParameters;
        this.f = ut.INSTANCE;
    }

    public abstract Object doWork(Continuation<? super ListenableWorker.Result> continuation);

    public at getCoroutineContext() {
        return this.f;
    }

    public Object getForegroundInfo(Continuation<? super ForegroundInfo> continuation) {
        throw new IllegalStateException("Not implemented");
    }

    @Override // androidx.work.ListenableWorker
    public final ListenableFuture<ForegroundInfo> getForegroundInfoAsync() {
        at coroutineContext = getCoroutineContext();
        hn0 hn0VarA = in0.a();
        coroutineContext.getClass();
        return ListenableFutureKt.b(f.d(coroutineContext, hn0VarA), new dc(this, null, (byte) 2));
    }

    @Override // androidx.work.ListenableWorker
    public final void onStopped() {
        super.onStopped();
    }

    public final Object setForeground(ForegroundInfo foregroundInfo, Continuation<? super w82> continuation) throws Throwable {
        ListenableFuture<Void> foregroundAsync = setForegroundAsync(foregroundInfo);
        foregroundAsync.getClass();
        Object objAwait = androidx.concurrent.futures.ListenableFutureKt.await(foregroundAsync, continuation);
        return objAwait == qt.COROUTINE_SUSPENDED ? objAwait : w82.INSTANCE;
    }

    public final Object setProgress(Data data, Continuation<? super w82> continuation) throws Throwable {
        ListenableFuture<Void> progressAsync = setProgressAsync(data);
        progressAsync.getClass();
        Object objAwait = androidx.concurrent.futures.ListenableFutureKt.await(progressAsync, continuation);
        return objAwait == qt.COROUTINE_SUSPENDED ? objAwait : w82.INSTANCE;
    }

    @Override // androidx.work.ListenableWorker
    public final ListenableFuture<ListenableWorker.Result> startWork() {
        CoroutineContext coroutineContext = !im0.c(getCoroutineContext(), ut.INSTANCE) ? getCoroutineContext() : this.e.getWorkerContext();
        coroutineContext.getClass();
        return ListenableFutureKt.b(coroutineContext.plus(in0.a()), new a(this, null));
    }
}
