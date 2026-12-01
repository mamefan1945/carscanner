package defpackage;

import androidx.concurrent.futures.ListenableFutureKt;
import androidx.work.ListenableWorker;
import androidx.work.Logger;
import androidx.work.WorkInfo;
import androidx.work.impl.constraints.WorkConstraintsTracker;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.workers.ConstraintTrackingWorkerKt;
import com.google.common.util.concurrent.ListenableFuture;
import java.util.concurrent.CancellationException;
import java.util.concurrent.atomic.AtomicInteger;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sr extends b02 implements Function2 {
    public ListenableFuture e;
    public rx1 f;
    public boolean g;
    public /* synthetic */ Object h;
    public final /* synthetic */ ListenableWorker i;
    public final /* synthetic */ WorkConstraintsTracker j;
    public final /* synthetic */ WorkSpec k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public sr(ListenableWorker listenableWorker, WorkConstraintsTracker workConstraintsTracker, WorkSpec workSpec, Continuation continuation) {
        super(2, continuation);
        this.i = listenableWorker;
        this.j = workConstraintsTracker;
        this.k = workSpec;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        sr srVar = new sr(this.i, this.j, this.k, continuation);
        srVar.h = obj;
        return srVar;
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((sr) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    /* JADX WARN: Code duplicated, block: B:30:0x00ae  */
    /* JADX WARN: Code duplicated, block: B:31:0x00af  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r1v0, types: [boolean] */
    /* JADX WARN: Type inference failed for: r1v1, types: [fn0] */
    /* JADX WARN: Type inference failed for: r1v4, types: [fn0] */
    /* JADX WARN: Type inference failed for: r1v6 */
    /* JADX WARN: Type inference failed for: r1v7 */
    @Override // defpackage.je
    public final Object k(Object obj) {
        CancellationException cancellationException;
        AtomicInteger atomicInteger;
        ListenableFuture<ListenableWorker.Result> listenableFuture;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        ?? r1 = this.g;
        ListenableWorker listenableWorker = this.i;
        boolean z = true;
        try {
            try {
                if (r1 == 0) {
                    d72.y(obj);
                    CoroutineScope coroutineScope = (CoroutineScope) this.h;
                    AtomicInteger atomicInteger2 = new AtomicInteger(WorkInfo.STOP_REASON_NOT_STOPPED);
                    ListenableFuture<ListenableWorker.Result> listenableFutureStartWork = listenableWorker.startWork();
                    listenableFutureStartWork.getClass();
                    rx1 rx1VarA = oh.a(coroutineScope, null, null, new rr(this.j, this.k, atomicInteger2, listenableFutureStartWork, null), 3);
                    try {
                        this.h = atomicInteger2;
                        this.e = listenableFutureStartWork;
                        this.f = rx1VarA;
                        this.g = true;
                        obj = ListenableFutureKt.await(listenableFutureStartWork, this);
                        if (obj == qtVar) {
                            return qtVar;
                        }
                        atomicInteger = atomicInteger2;
                        listenableFuture = listenableFutureStartWork;
                        r1 = rx1VarA;
                    } catch (CancellationException e) {
                        cancellationException = e;
                        atomicInteger = atomicInteger2;
                        listenableFuture = listenableFutureStartWork;
                        String str = ConstraintTrackingWorkerKt.a;
                        Logger.get().debug(str, "Delegated worker " + listenableWorker.getClass() + " was cancelled", cancellationException);
                        if (atomicInteger.get() != -256) {
                            z = false;
                        }
                        if (listenableFuture.isCancelled()) {
                            throw cancellationException;
                        }
                        throw cancellationException;
                    }
                } else {
                    if (r1 != 1) {
                        my1.k("call to 'resume' before 'invoke' with coroutine");
                        return null;
                    }
                    rx1 rx1Var = this.f;
                    listenableFuture = this.e;
                    atomicInteger = (AtomicInteger) this.h;
                    try {
                        d72.y(obj);
                        r1 = rx1Var;
                    } catch (CancellationException e2) {
                        cancellationException = e2;
                        String str2 = ConstraintTrackingWorkerKt.a;
                        Logger.get().debug(str2, "Delegated worker " + listenableWorker.getClass() + " was cancelled", cancellationException);
                        if (atomicInteger.get() != -256) {
                            z = false;
                        }
                        if (listenableFuture.isCancelled() || !z) {
                            throw cancellationException;
                        }
                        throw new or(atomicInteger.get());
                    }
                }
                ListenableWorker.Result result = (ListenableWorker.Result) obj;
                int i = dn0.a;
                r1.c(null);
                return result;
            } catch (Throwable th) {
                String str3 = ConstraintTrackingWorkerKt.a;
                Logger.get().debug(str3, "Delegated worker " + listenableWorker.getClass() + " threw exception in startWork.", th);
                throw th;
            }
        } catch (Throwable th2) {
            int i2 = dn0.a;
            r1.c(null);
            throw th2;
        }
    }
}
