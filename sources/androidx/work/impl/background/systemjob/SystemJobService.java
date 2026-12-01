package androidx.work.impl.background.systemjob;

import android.app.Application;
import android.app.job.JobParameters;
import android.app.job.JobService;
import android.os.Build;
import android.os.Looper;
import android.os.PersistableBundle;
import androidx.work.Logger;
import androidx.work.WorkInfo;
import androidx.work.WorkerParameters;
import androidx.work.impl.model.WorkGenerationalId;
import defpackage.b2;
import defpackage.b70;
import defpackage.d1;
import defpackage.l2;
import defpackage.m2;
import defpackage.my1;
import defpackage.sx1;
import defpackage.tx1;
import defpackage.v20;
import defpackage.vx1;
import defpackage.wg2;
import defpackage.wu0;
import defpackage.xd1;
import defpackage.yg2;
import java.util.Arrays;
import java.util.HashMap;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class SystemJobService extends JobService implements b70 {
    public static final String e = Logger.tagWithPrefix("SystemJobService");
    public yg2 a;
    public final HashMap b = new HashMap();
    public final vx1 c;
    public wg2 d;

    public SystemJobService() {
        int i = tx1.a;
        vx1.Companion.getClass();
        this.c = new wu0((byte) 1);
    }

    public static void a(String str) {
        if (Looper.getMainLooper().getThread() == Thread.currentThread()) {
            return;
        }
        my1.k(b2.q("Cannot invoke ", str, " on a background thread"));
    }

    public static WorkGenerationalId b(JobParameters jobParameters) {
        try {
            PersistableBundle extras = jobParameters.getExtras();
            if (extras == null || !extras.containsKey("EXTRA_WORK_SPEC_ID")) {
                return null;
            }
            return new WorkGenerationalId(extras.getString("EXTRA_WORK_SPEC_ID"), extras.getInt("EXTRA_WORK_SPEC_GENERATION"));
        } catch (NullPointerException unused) {
            return null;
        }
    }

    @Override // android.app.Service
    public final void onCreate() {
        super.onCreate();
        try {
            yg2 yg2VarB = yg2.b(getApplicationContext());
            this.a = yg2VarB;
            xd1 xd1Var = yg2VarB.f;
            this.d = new wg2(xd1Var, yg2VarB.d);
            xd1Var.b(this);
        } catch (IllegalStateException e2) {
            if (Application.class.equals(getApplication().getClass())) {
                Logger.get().warning(e, "Could not find WorkManager instance; this may be because an auto-backup is in progress. Ignoring JobScheduler commands for now. Please make sure that you are initializing WorkManager if you have manually disabled WorkManagerInitializer.");
            } else {
                v20.j("WorkManager needs to be initialized via a ContentProvider#onCreate() or an Application#onCreate().", e2);
            }
        }
    }

    @Override // android.app.Service
    public final void onDestroy() {
        super.onDestroy();
        yg2 yg2Var = this.a;
        if (yg2Var != null) {
            yg2Var.f.h(this);
        }
    }

    @Override // defpackage.b70
    public void onExecuted(WorkGenerationalId workGenerationalId, boolean z) {
        a("onExecuted");
        Logger.get().debug(e, workGenerationalId.getWorkSpecId() + " executed on JobScheduler");
        JobParameters jobParameters = (JobParameters) this.b.remove(workGenerationalId);
        this.c.k(workGenerationalId);
        if (jobParameters != null) {
            jobFinished(jobParameters, z);
        }
    }

    @Override // android.app.job.JobService
    public boolean onStartJob(JobParameters jobParameters) {
        WorkerParameters.RuntimeExtras runtimeExtras;
        a("onStartJob");
        yg2 yg2Var = this.a;
        String str = e;
        if (yg2Var == null) {
            Logger.get().debug(str, "WorkManager is not initialized; requesting retry.");
            jobFinished(jobParameters, true);
            return false;
        }
        WorkGenerationalId workGenerationalIdB = b(jobParameters);
        if (workGenerationalIdB == null) {
            Logger.get().error(str, "WorkSpec id not found!");
            return false;
        }
        HashMap map = this.b;
        if (map.containsKey(workGenerationalIdB)) {
            Logger.get().debug(str, "Job is already being executed by SystemJobService: " + workGenerationalIdB);
            return false;
        }
        Logger.get().debug(str, "onStartJob for " + workGenerationalIdB);
        map.put(workGenerationalIdB, jobParameters);
        int i = Build.VERSION.SDK_INT;
        if (i >= 24) {
            runtimeExtras = new WorkerParameters.RuntimeExtras();
            if (d1.s(jobParameters) != null) {
                runtimeExtras.triggeredContentUris = Arrays.asList(d1.s(jobParameters));
            }
            if (d1.r(jobParameters) != null) {
                runtimeExtras.triggeredContentAuthorities = Arrays.asList(d1.r(jobParameters));
            }
            if (i >= 28) {
                runtimeExtras.network = l2.k(jobParameters);
            }
        } else {
            runtimeExtras = null;
        }
        this.d.a(this.c.e(workGenerationalIdB), runtimeExtras);
        return true;
    }

    @Override // android.app.job.JobService
    public boolean onStopJob(JobParameters jobParameters) {
        boolean zContains;
        a("onStopJob");
        if (this.a == null) {
            Logger.get().debug(e, "WorkManager is not initialized; requesting retry.");
            return true;
        }
        WorkGenerationalId workGenerationalIdB = b(jobParameters);
        if (workGenerationalIdB == null) {
            Logger.get().error(e, "WorkSpec id not found!");
            return false;
        }
        Logger.get().debug(e, "onStopJob for " + workGenerationalIdB);
        this.b.remove(workGenerationalIdB);
        sx1 sx1VarK = this.c.k(workGenerationalIdB);
        if (sx1VarK != null) {
            int iB = Build.VERSION.SDK_INT >= 31 ? m2.b(jobParameters) : WorkInfo.STOP_REASON_UNKNOWN;
            wg2 wg2Var = this.d;
            wg2Var.getClass();
            wg2Var.b(sx1VarK, iB);
        }
        xd1 xd1Var = this.a.f;
        String workSpecId = workGenerationalIdB.getWorkSpecId();
        synchronized (xd1Var.k) {
            zContains = xd1Var.i.contains(workSpecId);
        }
        return !zContains;
    }
}
