package defpackage;

import android.app.PendingIntent;
import android.content.BroadcastReceiver;
import android.content.Context;
import android.os.Build;
import androidx.lifecycle.LiveData;
import androidx.work.Configuration;
import androidx.work.ExistingPeriodicWorkPolicy;
import androidx.work.ExistingWorkPolicy;
import androidx.work.ListenableFutureKt;
import androidx.work.Logger;
import androidx.work.Operation;
import androidx.work.OperationKt;
import androidx.work.PeriodicWorkRequest;
import androidx.work.Tracer;
import androidx.work.WorkContinuation;
import androidx.work.WorkManager;
import androidx.work.WorkQuery;
import androidx.work.WorkRequest;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.background.systemjob.SystemJobScheduler;
import androidx.work.impl.constraints.trackers.Trackers;
import androidx.work.impl.foreground.SystemForegroundDispatcher;
import androidx.work.impl.model.RawWorkInfoDaoKt;
import androidx.work.impl.model.WorkGenerationalId;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDaoKt;
import androidx.work.impl.utils.ForceStopRunnable;
import androidx.work.impl.utils.LiveDataUtils;
import androidx.work.impl.utils.PreferenceUtils;
import androidx.work.impl.utils.ProcessUtils;
import androidx.work.impl.utils.RawQueries;
import androidx.work.impl.utils.StatusRunnable;
import androidx.work.impl.utils.taskexecutor.SerialExecutor;
import androidx.work.impl.utils.taskexecutor.TaskExecutor;
import androidx.work.multiprocess.RemoteWorkManager;
import com.google.common.util.concurrent.ListenableFuture;
import java.util.Collections;
import java.util.List;
import java.util.Objects;
import java.util.UUID;
import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yg2 extends WorkManager {
    public static final int CONTENT_URI_TRIGGER_API_LEVEL = 24;
    public static final String REMOTE_WORK_MANAGER_CLIENT = "androidx.work.multiprocess.RemoteWorkManagerClient";
    public static final String l = Logger.tagWithPrefix("WorkManagerImpl");
    public static yg2 m = null;
    public static yg2 n = null;
    public static final Object o = new Object();
    public final Context a;
    public final Configuration b;
    public final WorkDatabase c;
    public final TaskExecutor d;
    public final List e;
    public final xd1 f;
    public final PreferenceUtils g;
    public boolean h = false;
    public BroadcastReceiver.PendingResult i;
    public volatile RemoteWorkManager j;
    public final Trackers k;

    public yg2(Context context, final Configuration configuration, TaskExecutor taskExecutor, final WorkDatabase workDatabase, final List list, xd1 xd1Var, Trackers trackers) {
        byte b = 0;
        Context applicationContext = context.getApplicationContext();
        Continuation continuation = null;
        if (Build.VERSION.SDK_INT >= 24 && applicationContext.isDeviceProtectedStorage()) {
            my1.k("Cannot initialize WorkManager in direct boot mode");
            throw null;
        }
        Logger.setLogger(new Logger.LogcatLogger(configuration.getMinimumLoggingLevel()));
        this.a = applicationContext;
        this.d = taskExecutor;
        this.c = workDatabase;
        this.f = xd1Var;
        this.k = trackers;
        this.b = configuration;
        this.e = list;
        at taskCoroutineDispatcher = taskExecutor.getTaskCoroutineDispatcher();
        taskCoroutineDispatcher.getClass();
        qs qsVarA = pt.a(taskCoroutineDispatcher);
        this.g = new PreferenceUtils(workDatabase);
        final SerialExecutor serialTaskExecutor = taskExecutor.getSerialTaskExecutor();
        String str = ar1.a;
        xd1Var.b(new b70() { // from class: zq1
            @Override // defpackage.b70
            public final void onExecuted(WorkGenerationalId workGenerationalId, boolean z) {
                serialTaskExecutor.execute(new fx(list, workGenerationalId, configuration, workDatabase, (byte) 2));
            }
        });
        taskExecutor.a(new ForceStopRunnable(applicationContext, this));
        String str2 = v82.a;
        if (ProcessUtils.isDefaultProcess(applicationContext, configuration)) {
            oh.a(qsVarA, null, null, new dc(new pa0(ah2.l(ka0.a(new pa0(workDatabase.h().hasUnfinishedWorkFlow(), new u82(4, null), b))), new dc(applicationContext, continuation, (byte) 6), (byte) 1), continuation, (byte) 3), 3);
        }
    }

    public static yg2 a() {
        synchronized (o) {
            try {
                yg2 yg2Var = m;
                if (yg2Var != null) {
                    return yg2Var;
                }
                return n;
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public static yg2 b(Context context) {
        yg2 yg2VarA;
        synchronized (o) {
            try {
                yg2VarA = a();
                if (yg2VarA == null) {
                    Context applicationContext = context.getApplicationContext();
                    if (!(applicationContext instanceof Configuration.Provider)) {
                        throw new IllegalStateException("WorkManager is not initialized properly.  You have explicitly disabled WorkManagerInitializer in your manifest, have not manually called WorkManager#initialize at this point, and your Application does not implement Configuration.Provider.");
                    }
                    initialize(applicationContext, ((Configuration.Provider) applicationContext).a());
                    yg2VarA = b(applicationContext);
                }
            } catch (Throwable th) {
                throw th;
            }
        }
        return yg2VarA;
    }

    public static void initialize(Context context, Configuration configuration) {
        synchronized (o) {
            try {
                yg2 yg2Var = m;
                if (yg2Var != null && n != null) {
                    throw new IllegalStateException("WorkManager is already initialized.  Did you try to initialize it manually without disabling WorkManagerInitializer? See WorkManager#initialize(Context, Configuration) or the class level Javadoc for more information.");
                }
                if (yg2Var == null) {
                    Context applicationContext = context.getApplicationContext();
                    yg2 yg2VarK = n;
                    if (yg2VarK == null) {
                        yg2VarK = ah2.k(applicationContext, configuration);
                        n = yg2VarK;
                    }
                    m = yg2VarK;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public static boolean isInitialized() {
        return a() != null;
    }

    @Override // androidx.work.WorkManager
    public final WorkContinuation beginUniqueWork(String str, ExistingWorkPolicy existingWorkPolicy, List list) {
        if (!list.isEmpty()) {
            return new mg2(this, str, existingWorkPolicy, list, null);
        }
        jj1.h("beginUniqueWork needs at least one OneTimeWorkRequest.");
        return null;
    }

    @Override // androidx.work.WorkManager
    public final WorkContinuation beginWith(List list) {
        if (!list.isEmpty()) {
            return new mg2(this, list);
        }
        jj1.h("beginWith needs at least one OneTimeWorkRequest.");
        return null;
    }

    public final void c() {
        synchronized (o) {
            try {
                this.h = true;
                BroadcastReceiver.PendingResult pendingResult = this.i;
                if (pendingResult != null) {
                    pendingResult.finish();
                    this.i = null;
                }
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    @Override // androidx.work.WorkManager
    public final Operation cancelAllWork() {
        Tracer tracer = this.b.getTracer();
        SerialExecutor serialTaskExecutor = this.d.getSerialTaskExecutor();
        serialTaskExecutor.getClass();
        return OperationKt.a(tracer, "CancelAllWork", serialTaskExecutor, new ob(this, (byte) 1));
    }

    @Override // androidx.work.WorkManager
    public final Operation cancelAllWorkByTag(String str) {
        str.getClass();
        Tracer tracer = this.b.getTracer();
        String strConcat = "CancelWorkByTag_".concat(str);
        SerialExecutor serialTaskExecutor = this.d.getSerialTaskExecutor();
        serialTaskExecutor.getClass();
        return OperationKt.a(tracer, strConcat, serialTaskExecutor, new bj(this, str));
    }

    @Override // androidx.work.WorkManager
    public final Operation cancelUniqueWork(String str) {
        str.getClass();
        Tracer tracer = this.b.getTracer();
        String strConcat = "CancelWorkByName_".concat(str);
        SerialExecutor serialTaskExecutor = this.d.getSerialTaskExecutor();
        serialTaskExecutor.getClass();
        return OperationKt.a(tracer, strConcat, serialTaskExecutor, new bj(str, this));
    }

    @Override // androidx.work.WorkManager
    public final Operation cancelWorkById(UUID uuid) {
        uuid.getClass();
        Tracer tracer = this.b.getTracer();
        SerialExecutor serialTaskExecutor = this.d.getSerialTaskExecutor();
        serialTaskExecutor.getClass();
        return OperationKt.a(tracer, "CancelWorkById", serialTaskExecutor, new he(this, uuid, (byte) 1));
    }

    @Override // androidx.work.WorkManager
    public final PendingIntent createCancelPendingIntent(UUID uuid) {
        String string = uuid.toString();
        Context context = this.a;
        return PendingIntent.getService(context, 0, SystemForegroundDispatcher.createCancelWorkIntent(context, string), Build.VERSION.SDK_INT >= 31 ? 167772160 : 134217728);
    }

    public final void d() {
        Configuration configuration = this.b;
        Tracer tracer = configuration.getTracer();
        tracer.getClass();
        boolean zIsEnabled = tracer.isEnabled();
        if (zIsEnabled) {
            try {
                tracer.b("ReschedulingWork");
            } finally {
                if (zIsEnabled) {
                    tracer.d();
                }
            }
        }
        SystemJobScheduler.cancelAllInAllNamespaces(this.a);
        WorkDatabase workDatabase = this.c;
        workDatabase.h().resetScheduledState();
        ar1.b(configuration, workDatabase, this.e);
    }

    public final void e() {
        try {
            this.j = (RemoteWorkManager) Class.forName(REMOTE_WORK_MANAGER_CLIENT).getConstructor(Context.class, yg2.class).newInstance(this.a, this);
        } catch (Throwable th) {
            Logger.get().debug(l, "Unable to initialize multi-process support", th);
        }
    }

    @Override // androidx.work.WorkManager
    public final Operation enqueue(List list) {
        if (!list.isEmpty()) {
            return new mg2(this, list).enqueue();
        }
        jj1.h("enqueue needs at least one WorkRequest.");
        return null;
    }

    @Override // androidx.work.WorkManager
    public final Operation enqueueUniquePeriodicWork(String str, ExistingPeriodicWorkPolicy existingPeriodicWorkPolicy, PeriodicWorkRequest periodicWorkRequest) {
        if (existingPeriodicWorkPolicy != ExistingPeriodicWorkPolicy.UPDATE) {
            return new mg2(this, str, existingPeriodicWorkPolicy == ExistingPeriodicWorkPolicy.KEEP ? ExistingWorkPolicy.KEEP : ExistingWorkPolicy.REPLACE, Collections.singletonList(periodicWorkRequest), null).enqueue();
        }
        str.getClass();
        periodicWorkRequest.getClass();
        Tracer tracer = this.b.getTracer();
        String strConcat = "enqueueUniquePeriodic_".concat(str);
        SerialExecutor serialTaskExecutor = this.d.getSerialTaskExecutor();
        serialTaskExecutor.getClass();
        return OperationKt.a(tracer, strConcat, serialTaskExecutor, new we(this, str, periodicWorkRequest));
    }

    @Override // androidx.work.WorkManager
    public final Operation enqueueUniqueWork(String str, ExistingWorkPolicy existingWorkPolicy, List list) {
        return new mg2(this, str, existingWorkPolicy, list, null).enqueue();
    }

    @Override // androidx.work.WorkManager
    public final Configuration getConfiguration() {
        return this.b;
    }

    @Override // androidx.work.WorkManager
    public final ListenableFuture getLastCancelAllTimeMillis() {
        SerialExecutor serialTaskExecutor = this.d.getSerialTaskExecutor();
        PreferenceUtils preferenceUtils = this.g;
        Objects.requireNonNull(preferenceUtils);
        return ListenableFutureKt.a(serialTaskExecutor, "getLastCancelAllTimeMillis", new ob(preferenceUtils, (byte) 22));
    }

    @Override // androidx.work.WorkManager
    public final LiveData getLastCancelAllTimeMillisLiveData() {
        return this.g.getLastCancelAllTimeMillisLiveData();
    }

    @Override // androidx.work.WorkManager
    public final ListenableFuture getWorkInfoById(UUID uuid) {
        WorkDatabase workDatabase = this.c;
        workDatabase.getClass();
        TaskExecutor taskExecutor = this.d;
        taskExecutor.getClass();
        uuid.getClass();
        return StatusRunnable.a(workDatabase, taskExecutor, new i(uuid, (byte) 14));
    }

    @Override // androidx.work.WorkManager
    public final Flow getWorkInfoByIdFlow(UUID uuid) {
        return WorkSpecDaoKt.getWorkStatusPojoFlowDataForIds(this.c.h(), uuid);
    }

    @Override // androidx.work.WorkManager
    public final LiveData getWorkInfoByIdLiveData(UUID uuid) {
        return LiveDataUtils.dedupedMappedLiveDataFor(this.c.h().getWorkStatusPojoLiveDataForIds(Collections.singletonList(uuid.toString())), new xg2(), this.d);
    }

    @Override // androidx.work.WorkManager
    public final ListenableFuture getWorkInfos(WorkQuery workQuery) {
        WorkDatabase workDatabase = this.c;
        workDatabase.getClass();
        TaskExecutor taskExecutor = this.d;
        taskExecutor.getClass();
        workQuery.getClass();
        return StatusRunnable.a(workDatabase, taskExecutor, new i(workQuery, (byte) 15));
    }

    @Override // androidx.work.WorkManager
    public final ListenableFuture getWorkInfosByTag(String str) {
        WorkDatabase workDatabase = this.c;
        workDatabase.getClass();
        TaskExecutor taskExecutor = this.d;
        taskExecutor.getClass();
        str.getClass();
        return StatusRunnable.a(workDatabase, taskExecutor, new fy(str, (byte) 7));
    }

    @Override // androidx.work.WorkManager
    public final Flow getWorkInfosByTagFlow(String str) {
        return WorkSpecDaoKt.getWorkStatusPojoFlowForTag(this.c.h(), this.d.getTaskCoroutineDispatcher(), str);
    }

    @Override // androidx.work.WorkManager
    public final LiveData getWorkInfosByTagLiveData(String str) {
        return LiveDataUtils.dedupedMappedLiveDataFor(this.c.h().getWorkStatusPojoLiveDataForTag(str), WorkSpec.WORK_INFO_MAPPER, this.d);
    }

    @Override // androidx.work.WorkManager
    public final Flow getWorkInfosFlow(WorkQuery workQuery) {
        return RawWorkInfoDaoKt.getWorkInfoPojosFlow(this.c.d(), this.d.getTaskCoroutineDispatcher(), RawQueries.toRawQuery(workQuery));
    }

    @Override // androidx.work.WorkManager
    public final ListenableFuture getWorkInfosForUniqueWork(String str) {
        WorkDatabase workDatabase = this.c;
        workDatabase.getClass();
        TaskExecutor taskExecutor = this.d;
        taskExecutor.getClass();
        str.getClass();
        return StatusRunnable.a(workDatabase, taskExecutor, new fy(str, (byte) 6));
    }

    @Override // androidx.work.WorkManager
    public final Flow getWorkInfosForUniqueWorkFlow(String str) {
        return WorkSpecDaoKt.getWorkStatusPojoFlowForName(this.c.h(), this.d.getTaskCoroutineDispatcher(), str);
    }

    @Override // androidx.work.WorkManager
    public final LiveData getWorkInfosForUniqueWorkLiveData(String str) {
        return LiveDataUtils.dedupedMappedLiveDataFor(this.c.h().getWorkStatusPojoLiveDataForName(str), WorkSpec.WORK_INFO_MAPPER, this.d);
    }

    @Override // androidx.work.WorkManager
    public final LiveData getWorkInfosLiveData(WorkQuery workQuery) {
        return LiveDataUtils.dedupedMappedLiveDataFor(this.c.d().getWorkInfoPojosLiveData(RawQueries.toRawQuery(workQuery)), WorkSpec.WORK_INFO_MAPPER, this.d);
    }

    @Override // androidx.work.WorkManager
    public final Operation pruneWork() {
        WorkDatabase workDatabase = this.c;
        workDatabase.getClass();
        Configuration configuration = this.b;
        configuration.getClass();
        TaskExecutor taskExecutor = this.d;
        taskExecutor.getClass();
        Tracer tracer = configuration.getTracer();
        SerialExecutor serialTaskExecutor = taskExecutor.getSerialTaskExecutor();
        serialTaskExecutor.getClass();
        return OperationKt.a(tracer, "PruneWork", serialTaskExecutor, new ob(workDatabase, (byte) 13));
    }

    @Override // androidx.work.WorkManager
    public final ListenableFuture updateWork(WorkRequest workRequest) {
        workRequest.getClass();
        SerialExecutor serialTaskExecutor = this.d.getSerialTaskExecutor();
        serialTaskExecutor.getClass();
        return ListenableFutureKt.a(serialTaskExecutor, "updateWorkImpl", new he(this, workRequest, (byte) 6));
    }
}
