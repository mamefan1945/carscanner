package defpackage;

import android.content.Context;
import androidx.core.util.Consumer;
import androidx.work.Clock;
import androidx.work.Configuration;
import androidx.work.Data;
import androidx.work.ForegroundUpdater;
import androidx.work.InputMerger;
import androidx.work.ListenableWorker;
import androidx.work.Logger;
import androidx.work.WorkInfo;
import androidx.work.WorkerExceptionInfo;
import androidx.work.WorkerFactory;
import androidx.work.WorkerParameters;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.foreground.ForegroundProcessor;
import androidx.work.impl.model.DependencyDao;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao;
import androidx.work.impl.utils.WorkForegroundUpdater;
import androidx.work.impl.utils.WorkProgressUpdater;
import androidx.work.impl.utils.WorkerExceptionUtilsKt;
import androidx.work.impl.utils.taskexecutor.WorkManagerTaskExecutor;
import java.util.ArrayList;
import java.util.UUID;
import java.util.concurrent.CancellationException;
import java.util.concurrent.Executor;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.g;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ei2 {
    public final WorkSpec a;
    public final Context b;
    public final String c;
    public final WorkerParameters.RuntimeExtras d;
    public final WorkManagerTaskExecutor e;
    public final Configuration f;
    public final Clock g;
    public final ForegroundProcessor h;
    public final WorkDatabase i;
    public final WorkSpecDao j;
    public final DependencyDao k;
    public final ArrayList l;
    public final String m;
    public final hn0 n;

    public ei2(vh2 vh2Var) {
        WorkSpec workSpec = vh2Var.e;
        this.a = workSpec;
        this.b = vh2Var.g;
        String str = workSpec.id;
        this.c = str;
        this.d = vh2Var.h;
        this.e = vh2Var.b;
        Configuration configuration = vh2Var.a;
        this.f = configuration;
        this.g = configuration.getClock();
        this.h = vh2Var.c;
        WorkDatabase workDatabase = vh2Var.d;
        this.i = workDatabase;
        this.j = workDatabase.h();
        this.k = workDatabase.b();
        ArrayList arrayList = vh2Var.f;
        this.l = arrayList;
        this.m = b2.s(b2.v("Work [ id=", str, ", tags={ "), uo.L(arrayList, ",", null, null, null, 62), " } ]");
        this.n = in0.a();
    }

    public final void a(int i) {
        WorkInfo.State state = WorkInfo.State.ENQUEUED;
        WorkSpecDao workSpecDao = this.j;
        String str = this.c;
        workSpecDao.setState(state, str);
        workSpecDao.setLastEnqueueTime(str, this.g.currentTimeMillis());
        workSpecDao.resetWorkSpecNextScheduleTimeOverride(str, this.a.getNextScheduleTimeOverrideGeneration());
        workSpecDao.markWorkSpecScheduled(str, -1L);
        workSpecDao.setStopReason(str, i);
    }

    public final void b() {
        long jCurrentTimeMillis = this.g.currentTimeMillis();
        WorkSpecDao workSpecDao = this.j;
        String str = this.c;
        workSpecDao.setLastEnqueueTime(str, jCurrentTimeMillis);
        workSpecDao.setState(WorkInfo.State.ENQUEUED, str);
        workSpecDao.resetWorkSpecRunAttemptCount(str);
        workSpecDao.resetWorkSpecNextScheduleTimeOverride(str, this.a.getNextScheduleTimeOverrideGeneration());
        workSpecDao.incrementPeriodCount(str);
        workSpecDao.markWorkSpecScheduled(str, -1L);
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0017  */
    /* JADX WARN: Multi-variable type inference failed */
    /* JADX WARN: Type inference failed for: r8v4, types: [uh2] */
    public final Object c(ss ssVar) {
        ci2 ci2Var;
        Data dataMerge;
        Configuration configuration;
        WorkerParameters workerParameters;
        if (ssVar instanceof ci2) {
            ci2Var = (ci2) ssVar;
            int i = ci2Var.g;
            if ((i & Integer.MIN_VALUE) != 0) {
                ci2Var.g = i - Integer.MIN_VALUE;
            } else {
                ci2Var = new ci2(this, ssVar);
            }
        } else {
            ci2Var = new ci2(this, ssVar);
        }
        Object objB = ci2Var.e;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = ci2Var.g;
        String str = this.m;
        Configuration configuration2 = this.f;
        WorkSpec workSpec = this.a;
        try {
            if (i2 == 0) {
                d72.y(objB);
                final boolean zIsEnabled = configuration2.getTracer().isEnabled();
                final String traceTag = workSpec.getTraceTag();
                if (zIsEnabled && traceTag != null) {
                    configuration2.getTracer().j(traceTag, workSpec.hashCode());
                }
                th2 th2Var = new th2(this, (byte) 0);
                WorkDatabase workDatabase = this.i;
                if (((Boolean) workDatabase.runInTransaction(th2Var)).booleanValue()) {
                    return new yh2();
                }
                boolean zIsPeriodic = workSpec.isPeriodic();
                String str2 = this.c;
                if (zIsPeriodic) {
                    dataMerge = workSpec.input;
                } else {
                    InputMerger inputMergerCreateInputMergerWithDefaultFallback = configuration2.getInputMergerFactory().createInputMergerWithDefaultFallback(workSpec.inputMergerClassName);
                    if (inputMergerCreateInputMergerWithDefaultFallback == null) {
                        String str3 = gi2.a;
                        Logger.get().error(str3, "Could not create Input Merger " + workSpec.inputMergerClassName);
                        return new wh2();
                    }
                    dataMerge = inputMergerCreateInputMergerWithDefaultFallback.merge(uo.P(this.j.getInputsFromPrerequisites(str2), vo.h(workSpec.input)));
                }
                Data data = dataMerge;
                UUID uuidFromString = UUID.fromString(str2);
                int i3 = workSpec.runAttemptCount;
                int generation = workSpec.getGeneration();
                Executor executor = configuration2.getExecutor();
                CoroutineContext workerCoroutineContext = configuration2.getWorkerCoroutineContext();
                WorkerFactory workerFactory = configuration2.getWorkerFactory();
                WorkManagerTaskExecutor workManagerTaskExecutor = this.e;
                configuration = configuration2;
                WorkerParameters workerParameters2 = new WorkerParameters(uuidFromString, data, this.l, this.d, i3, generation, executor, workerCoroutineContext, workManagerTaskExecutor, workerFactory, new WorkProgressUpdater(workDatabase, workManagerTaskExecutor), new WorkForegroundUpdater(workDatabase, this.h, workManagerTaskExecutor));
                try {
                    final ListenableWorker listenableWorkerCreateWorkerWithDefaultFallback = configuration.getWorkerFactory().createWorkerWithDefaultFallback(this.b, workSpec.workerClassName, workerParameters2);
                    listenableWorkerCreateWorkerWithDefaultFallback.setUsed();
                    CoroutineContext coroutineContext = ci2Var.b;
                    coroutineContext.getClass();
                    g gVar = coroutineContext.get(fn0.Key);
                    gVar.getClass();
                    fn0 fn0Var = (fn0) gVar;
                    fn0Var.i(new Function1() { // from class: uh2
                        @Override // kotlin.jvm.functions.Function1
                        public final Object invoke(Object obj) {
                            String str4;
                            Throwable th = (Throwable) obj;
                            if (th instanceof qh2) {
                                listenableWorkerCreateWorkerWithDefaultFallback.stop(((qh2) th).a);
                            }
                            if (zIsEnabled && (str4 = traceTag) != null) {
                                ei2 ei2Var = this;
                                ei2Var.f.getTracer().g(str4, ei2Var.a.hashCode());
                            }
                            return w82.INSTANCE;
                        }
                    });
                    Object objRunInTransaction = workDatabase.runInTransaction(new th2(this, (byte) 1));
                    objRunInTransaction.getClass();
                    if (!((Boolean) objRunInTransaction).booleanValue()) {
                        return new yh2();
                    }
                    if (fn0Var.isCancelled()) {
                        return new yh2();
                    }
                    ForegroundUpdater foregroundUpdater = workerParameters2.getForegroundUpdater();
                    foregroundUpdater.getClass();
                    Executor mainThreadExecutor = workManagerTaskExecutor.getMainThreadExecutor();
                    mainThreadExecutor.getClass();
                    at atVarK = y23.k(mainThreadExecutor);
                    try {
                        di2 di2Var = new di2(this, listenableWorkerCreateWorkerWithDefaultFallback, foregroundUpdater, null);
                        ci2Var.d = workerParameters2;
                        ci2Var.g = 1;
                        objB = oh.b(atVarK, di2Var, ci2Var);
                        if (objB == qtVar) {
                            return qtVar;
                        }
                        workerParameters = workerParameters2;
                        ListenableWorker.Result result = (ListenableWorker.Result) objB;
                        result.getClass();
                        return new xh2(result);
                    } catch (Throwable th) {
                        th = th;
                        workerParameters = workerParameters2;
                    }
                } catch (Throwable th2) {
                    String str4 = gi2.a;
                    Logger.get().error(str4, "Could not create Worker " + workSpec.workerClassName);
                    Consumer<WorkerExceptionInfo> workerInitializationExceptionHandler = configuration.getWorkerInitializationExceptionHandler();
                    if (workerInitializationExceptionHandler != null) {
                        WorkerExceptionUtilsKt.safeAccept(workerInitializationExceptionHandler, new WorkerExceptionInfo(workSpec.workerClassName, workerParameters2, th2), str4);
                    }
                    return new wh2();
                }
            } else {
                if (i2 != 1) {
                    my1.k("call to 'resume' before 'invoke' with coroutine");
                    return null;
                }
                workerParameters = ci2Var.d;
                try {
                    d72.y(objB);
                    configuration = configuration2;
                    try {
                        ListenableWorker.Result result2 = (ListenableWorker.Result) objB;
                        result2.getClass();
                        return new xh2(result2);
                    } catch (Throwable th3) {
                        th = th3;
                    }
                } catch (Throwable th4) {
                    th = th4;
                    configuration = configuration2;
                }
            }
            String str5 = gi2.a;
            Logger.get().error(str5, str.concat(" failed because it threw an exception/error"), th);
            Consumer<WorkerExceptionInfo> workerExecutionExceptionHandler = configuration.getWorkerExecutionExceptionHandler();
            if (workerExecutionExceptionHandler != null) {
                WorkerExceptionUtilsKt.safeAccept(workerExecutionExceptionHandler, new WorkerExceptionInfo(workSpec.workerClassName, workerParameters, th), str5);
            }
            return new wh2();
        } catch (CancellationException e) {
            Logger.get().info(gi2.a, str.concat(" was cancelled"), e);
            throw e;
        }
    }

    public final void d(ListenableWorker.Result result) {
        String str = this.c;
        ArrayList arrayListK = vo.k(str);
        while (true) {
            boolean zIsEmpty = arrayListK.isEmpty();
            WorkSpecDao workSpecDao = this.j;
            if (zIsEmpty) {
                Data outputData = ((ListenableWorker.Result.Failure) result).getOutputData();
                outputData.getClass();
                workSpecDao.resetWorkSpecNextScheduleTimeOverride(str, this.a.getNextScheduleTimeOverrideGeneration());
                workSpecDao.setOutput(str, outputData);
                return;
            }
            String str2 = (String) ap.C(arrayListK);
            if (workSpecDao.getState(str2) != WorkInfo.State.CANCELLED) {
                workSpecDao.setState(WorkInfo.State.FAILED, str2);
            }
            arrayListK.addAll(this.k.getDependentWorkIds(str2));
        }
    }
}
