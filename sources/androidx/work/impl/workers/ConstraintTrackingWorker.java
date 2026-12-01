package androidx.work.impl.workers;

import android.content.Context;
import android.os.Build;
import androidx.core.util.Consumer;
import androidx.work.CoroutineWorker;
import androidx.work.ListenableWorker;
import androidx.work.Logger;
import androidx.work.WorkInfo;
import androidx.work.WorkerExceptionInfo;
import androidx.work.WorkerParameters;
import androidx.work.impl.constraints.WorkConstraintsTracker;
import androidx.work.impl.constraints.trackers.Trackers;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao;
import androidx.work.impl.utils.WorkerExceptionUtilsKt;
import defpackage.at;
import defpackage.d72;
import defpackage.er1;
import defpackage.my1;
import defpackage.oh;
import defpackage.or;
import defpackage.pr;
import defpackage.qr;
import defpackage.qt;
import defpackage.sr;
import defpackage.ss;
import defpackage.tr;
import defpackage.ur;
import defpackage.vo;
import defpackage.y23;
import defpackage.yg2;
import java.util.concurrent.CancellationException;
import java.util.concurrent.Executor;
import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ConstraintTrackingWorker extends CoroutineWorker {
    public final WorkerParameters g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ConstraintTrackingWorker(Context context, WorkerParameters workerParameters) {
        super(context, workerParameters);
        context.getClass();
        workerParameters.getClass();
        this.g = workerParameters;
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public final Object a(ListenableWorker listenableWorker, WorkConstraintsTracker workConstraintsTracker, WorkSpec workSpec, ss ssVar) {
        qr qrVar;
        if (ssVar instanceof qr) {
            qrVar = (qr) ssVar;
            int i = qrVar.f;
            if ((i & Integer.MIN_VALUE) != 0) {
                qrVar.f = i - Integer.MIN_VALUE;
            } else {
                qrVar = new qr(this, ssVar);
            }
        } else {
            qrVar = new qr(this, ssVar);
        }
        Object objP = qrVar.d;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = qrVar.f;
        if (i2 == 0) {
            d72.y(objP);
            sr srVar = new sr(listenableWorker, workConstraintsTracker, workSpec, null);
            qrVar.f = 1;
            er1 er1Var = new er1(qrVar, qrVar.getContext());
            objP = vo.p(er1Var, true, er1Var, srVar);
            if (objP == qtVar) {
                return qtVar;
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(objP);
        }
        objP.getClass();
        return objP;
    }

    /* JADX WARN: Code duplicated, block: B:8:0x0016  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r11v3, types: [androidx.work.WorkerFactory] */
    /* JADX WARN: Type inference failed for: r2v0, types: [androidx.work.WorkerParameters] */
    /* JADX WARN: Type inference failed for: r2v1 */
    /* JADX WARN: Type inference failed for: r2v11 */
    /* JADX WARN: Type inference failed for: r2v12 */
    /* JADX WARN: Type inference failed for: r2v2, types: [androidx.work.ListenableWorker] */
    /* JADX WARN: Type inference failed for: r2v5 */
    /* JADX WARN: Type inference failed for: r2v9 */
    public final Object b(ss ssVar) {
        tr trVar;
        int stopReason;
        ?? r2 = this.g;
        if (ssVar instanceof tr) {
            trVar = (tr) ssVar;
            int i = trVar.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                trVar.g = i - Integer.MIN_VALUE;
            } else {
                trVar = new tr(this, ssVar);
            }
        } else {
            trVar = new tr(this, ssVar);
        }
        tr trVar2 = trVar;
        Object objB = trVar2.e;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = trVar2.g;
        try {
            if (i2 == 0) {
                d72.y(objB);
                String string = getInputData().getString(ConstraintTrackingWorkerKt.ARGUMENT_CLASS_NAME);
                if (string == null || string.length() == 0) {
                    Logger.get().error(ConstraintTrackingWorkerKt.a, "No worker to delegate to.");
                    ListenableWorker.Result resultFailure = ListenableWorker.Result.failure();
                    resultFailure.getClass();
                    return resultFailure;
                }
                yg2 yg2VarB = yg2.b(getApplicationContext());
                yg2VarB.getClass();
                WorkSpecDao workSpecDaoH = yg2VarB.c.h();
                String string2 = getId().toString();
                string2.getClass();
                WorkSpec workSpec = workSpecDaoH.getWorkSpec(string2);
                if (workSpec == null) {
                    ListenableWorker.Result resultFailure2 = ListenableWorker.Result.failure();
                    resultFailure2.getClass();
                    return resultFailure2;
                }
                Trackers trackers = yg2VarB.k;
                trackers.getClass();
                WorkConstraintsTracker workConstraintsTracker = new WorkConstraintsTracker(trackers);
                if (!workConstraintsTracker.areAllConstraintsMet(workSpec)) {
                    String str = ConstraintTrackingWorkerKt.a;
                    Logger.get().debug(str, "Constraints not met for delegate " + string + ". Requesting retry.");
                    ListenableWorker.Result resultRetry = ListenableWorker.Result.retry();
                    resultRetry.getClass();
                    return resultRetry;
                }
                Logger.get().debug(ConstraintTrackingWorkerKt.a, "Constraints met for delegate ".concat(string));
                try {
                    ?? workerFactory = getWorkerFactory();
                    Context applicationContext = getApplicationContext();
                    applicationContext.getClass();
                    ListenableWorker listenableWorkerCreateWorkerWithDefaultFallback = workerFactory.createWorkerWithDefaultFallback(applicationContext, string, r2);
                    Executor mainThreadExecutor = r2.getTaskExecutor().getMainThreadExecutor();
                    mainThreadExecutor.getClass();
                    try {
                        at atVarK = y23.k(mainThreadExecutor);
                        ListenableWorker listenableWorker = listenableWorkerCreateWorkerWithDefaultFallback;
                        ur urVar = new ur(this, listenableWorker, workConstraintsTracker, workSpec, null);
                        trVar2.d = listenableWorker;
                        trVar2.g = 1;
                        objB = oh.b(atVarK, urVar, trVar2);
                        r2 = listenableWorker;
                        if (objB == qtVar) {
                            return qtVar;
                        }
                    } catch (CancellationException e) {
                        e = e;
                        r2 = listenableWorkerCreateWorkerWithDefaultFallback;
                        if (isStopped() || (e instanceof or)) {
                            if (Build.VERSION.SDK_INT < 31) {
                                stopReason = WorkInfo.STOP_REASON_UNKNOWN;
                            } else if (isStopped()) {
                                stopReason = getStopReason();
                            } else {
                                if (!(e instanceof or)) {
                                    my1.k("Unreachable");
                                    return null;
                                }
                                stopReason = ((or) e).a;
                            }
                            r2.stop(stopReason);
                        }
                        if (!(e instanceof or)) {
                            throw e;
                        }
                        ListenableWorker.Result resultRetry2 = ListenableWorker.Result.retry();
                        resultRetry2.getClass();
                        return resultRetry2;
                    }
                } catch (Throwable th) {
                    String str2 = ConstraintTrackingWorkerKt.a;
                    Logger.get().debug(str2, "No worker to delegate to.");
                    Consumer<WorkerExceptionInfo> workerInitializationExceptionHandler = yg2VarB.b.getWorkerInitializationExceptionHandler();
                    if (workerInitializationExceptionHandler != null) {
                        WorkerExceptionUtilsKt.safeAccept(workerInitializationExceptionHandler, new WorkerExceptionInfo(string, r2, th), str2);
                    }
                    ListenableWorker.Result resultFailure3 = ListenableWorker.Result.failure();
                    resultFailure3.getClass();
                    return resultFailure3;
                }
            } else {
                if (i2 != 1) {
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                ListenableWorker listenableWorker2 = trVar2.d;
                d72.y(objB);
                r2 = listenableWorker2;
            }
            return (ListenableWorker.Result) objB;
        } catch (CancellationException e2) {
            e = e2;
        }
    }

    @Override // androidx.work.CoroutineWorker
    public Object doWork(Continuation<? super ListenableWorker.Result> continuation) {
        Executor backgroundExecutor = getBackgroundExecutor();
        backgroundExecutor.getClass();
        return oh.b(y23.k(backgroundExecutor), new pr(this, null), continuation);
    }
}
