package androidx.work.impl.utils;

import android.app.ActivityManager;
import android.app.AlarmManager;
import android.app.ApplicationExitInfo;
import android.app.PendingIntent;
import android.app.job.JobInfo;
import android.app.job.JobScheduler;
import android.content.ComponentName;
import android.content.Context;
import android.content.Intent;
import android.database.sqlite.SQLiteAccessPermException;
import android.database.sqlite.SQLiteCantOpenDatabaseException;
import android.database.sqlite.SQLiteConstraintException;
import android.database.sqlite.SQLiteDatabaseCorruptException;
import android.database.sqlite.SQLiteDatabaseLockedException;
import android.database.sqlite.SQLiteDiskIOException;
import android.database.sqlite.SQLiteException;
import android.database.sqlite.SQLiteFullException;
import android.database.sqlite.SQLiteTableLockedException;
import android.os.Build;
import android.text.TextUtils;
import androidx.core.app.NotificationCompat;
import androidx.core.util.Consumer;
import androidx.work.Configuration;
import androidx.work.Logger;
import androidx.work.WorkInfo;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.background.systemjob.JobSchedulerExtKt;
import androidx.work.impl.background.systemjob.SystemJobScheduler;
import androidx.work.impl.model.WorkGenerationalId;
import androidx.work.impl.model.WorkProgressDao;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao;
import defpackage.ar1;
import defpackage.d1;
import defpackage.pg2;
import defpackage.u0;
import defpackage.yg2;
import java.util.ArrayList;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ForceStopRunnable implements Runnable {
    public static final String e = Logger.tagWithPrefix("ForceStopRunnable");
    public static final long f = 315360000000L;
    public final Context a;
    public final yg2 b;
    public final PreferenceUtils c;
    public int d = 0;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class BroadcastReceiver extends android.content.BroadcastReceiver {
        public static final String a = Logger.tagWithPrefix("ForceStopRunnable$Rcvr");

        @Override // android.content.BroadcastReceiver
        public void onReceive(Context context, Intent intent) {
            if (intent == null || !"ACTION_FORCE_STOP_RESCHEDULE".equals(intent.getAction())) {
                return;
            }
            Logger.get().verbose(a, "Rescheduling alarm that keeps track of force-stops.");
            ForceStopRunnable.a(context);
        }
    }

    public ForceStopRunnable(Context context, yg2 yg2Var) {
        this.a = context.getApplicationContext();
        this.b = yg2Var;
        this.c = yg2Var.g;
    }

    public static void a(Context context) {
        AlarmManager alarmManager = (AlarmManager) context.getSystemService(NotificationCompat.CATEGORY_ALARM);
        int i = Build.VERSION.SDK_INT >= 31 ? 167772160 : 134217728;
        Intent intent = new Intent();
        intent.setComponent(new ComponentName(context, (Class<?>) BroadcastReceiver.class));
        intent.setAction("ACTION_FORCE_STOP_RESCHEDULE");
        PendingIntent broadcast = PendingIntent.getBroadcast(context, -1, intent, i);
        long jCurrentTimeMillis = System.currentTimeMillis() + f;
        if (alarmManager != null) {
            alarmManager.setExact(0, jCurrentTimeMillis, broadcast);
        }
    }

    public boolean cleanUp() {
        boolean z;
        WorkDatabase workDatabase = this.b.c;
        String str = SystemJobScheduler.f;
        Context context = this.a;
        JobScheduler wmJobScheduler = JobSchedulerExtKt.getWmJobScheduler(context);
        ArrayList arrayListC = SystemJobScheduler.c(context, wmJobScheduler);
        List workSpecIds = workDatabase.e().getWorkSpecIds();
        HashSet hashSet = new HashSet(arrayListC != null ? arrayListC.size() : 0);
        if (arrayListC != null && !arrayListC.isEmpty()) {
            int size = arrayListC.size();
            int i = 0;
            while (i < size) {
                Object obj = arrayListC.get(i);
                i++;
                JobInfo jobInfo = (JobInfo) obj;
                WorkGenerationalId workGenerationalIdD = SystemJobScheduler.d(jobInfo);
                if (workGenerationalIdD != null) {
                    hashSet.add(workGenerationalIdD.getWorkSpecId());
                } else {
                    SystemJobScheduler.a(wmJobScheduler, jobInfo.getId());
                }
            }
        }
        Iterator it = workSpecIds.iterator();
        while (true) {
            if (!it.hasNext()) {
                z = false;
                break;
            }
            if (!hashSet.contains((String) it.next())) {
                Logger.get().debug(SystemJobScheduler.f, "Reconciling jobs");
                z = true;
                break;
            }
        }
        if (z) {
            workDatabase.beginTransaction();
            try {
                WorkSpecDao workSpecDaoH = workDatabase.h();
                Iterator it2 = workSpecIds.iterator();
                while (it2.hasNext()) {
                    workSpecDaoH.markWorkSpecScheduled((String) it2.next(), -1L);
                }
                workDatabase.setTransactionSuccessful();
                workDatabase.endTransaction();
            } catch (Throwable th) {
                workDatabase.endTransaction();
                throw th;
            }
        }
        WorkSpecDao workSpecDaoH2 = workDatabase.h();
        WorkProgressDao workProgressDaoG = workDatabase.g();
        workDatabase.beginTransaction();
        try {
            List<WorkSpec> runningWork = workSpecDaoH2.getRunningWork();
            boolean z2 = (runningWork == null || runningWork.isEmpty()) ? false : true;
            if (z2) {
                for (WorkSpec workSpec : runningWork) {
                    workSpecDaoH2.setState(WorkInfo.State.ENQUEUED, workSpec.id);
                    workSpecDaoH2.setStopReason(workSpec.id, WorkInfo.STOP_REASON_UNKNOWN);
                    workSpecDaoH2.markWorkSpecScheduled(workSpec.id, -1L);
                }
            }
            workProgressDaoG.deleteAll();
            workDatabase.setTransactionSuccessful();
            workDatabase.endTransaction();
            return z2 || z;
        } catch (Throwable th2) {
            workDatabase.endTransaction();
            throw th2;
        }
    }

    public void forceStopRunnable() {
        yg2 yg2Var = this.b;
        Configuration configuration = yg2Var.b;
        boolean zCleanUp = cleanUp();
        boolean zShouldRescheduleWorkers = shouldRescheduleWorkers();
        String str = e;
        if (zShouldRescheduleWorkers) {
            Logger.get().debug(str, "Rescheduling Workers.");
            yg2Var.d();
            yg2Var.g.setNeedsReschedule(false);
        } else {
            if (isForceStopped()) {
                Logger.get().debug(str, "Application was force-stopped, rescheduling.");
                yg2Var.d();
                this.c.setLastForceStopEventMillis(configuration.getClock().currentTimeMillis());
                return;
            }
            if (zCleanUp) {
                Logger.get().debug(str, "Found unfinished work, scheduling it.");
                ar1.b(configuration, yg2Var.c, yg2Var.e);
            }
        }
    }

    public boolean isForceStopped() {
        Context context = this.a;
        try {
            int i = Build.VERSION.SDK_INT;
            int i2 = i >= 31 ? 570425344 : 536870912;
            Intent intent = new Intent();
            intent.setComponent(new ComponentName(context, (Class<?>) BroadcastReceiver.class));
            intent.setAction("ACTION_FORCE_STOP_RESCHEDULE");
            PendingIntent broadcast = PendingIntent.getBroadcast(context, -1, intent, i2);
            if (i >= 30) {
                if (broadcast != null) {
                    broadcast.cancel();
                }
                List historicalProcessExitReasons = ((ActivityManager) context.getSystemService("activity")).getHistoricalProcessExitReasons(null, 0, 0);
                if (historicalProcessExitReasons != null && !historicalProcessExitReasons.isEmpty()) {
                    long lastForceStopEventMillis = this.c.getLastForceStopEventMillis();
                    for (int i3 = 0; i3 < historicalProcessExitReasons.size(); i3++) {
                        ApplicationExitInfo applicationExitInfoG = u0.g(historicalProcessExitReasons.get(i3));
                        if (applicationExitInfoG.getReason() == 10 && applicationExitInfoG.getTimestamp() >= lastForceStopEventMillis) {
                            return true;
                        }
                    }
                }
            } else if (broadcast == null) {
                a(context);
                return true;
            }
            return false;
        } catch (IllegalArgumentException e2) {
            e = e2;
            Logger.get().warning(e, "Ignoring exception", e);
            return true;
        } catch (SecurityException e3) {
            e = e3;
            Logger.get().warning(e, "Ignoring exception", e);
            return true;
        }
    }

    public boolean multiProcessChecks() {
        Configuration configuration = this.b.b;
        boolean zIsEmpty = TextUtils.isEmpty(configuration.getDefaultProcessName());
        String str = e;
        if (zIsEmpty) {
            Logger.get().debug(str, "The default process name was not specified.");
            return true;
        }
        boolean zIsDefaultProcess = ProcessUtils.isDefaultProcess(this.a, configuration);
        Logger.get().debug(str, "Is default app process = " + zIsDefaultProcess);
        return zIsDefaultProcess;
    }

    @Override // java.lang.Runnable
    public void run() {
        int i;
        Context context = this.a;
        String str = e;
        yg2 yg2Var = this.b;
        Configuration configuration = yg2Var.b;
        try {
            if (!multiProcessChecks()) {
                yg2Var.c();
                return;
            }
            while (true) {
                try {
                    pg2.a(context);
                    Logger.get().debug(str, "Performing cleanup operations.");
                    try {
                        forceStopRunnable();
                        break;
                    } catch (SQLiteAccessPermException | SQLiteCantOpenDatabaseException | SQLiteConstraintException | SQLiteDatabaseCorruptException | SQLiteDatabaseLockedException | SQLiteDiskIOException | SQLiteFullException | SQLiteTableLockedException e2) {
                        i = this.d + 1;
                        this.d = i;
                        if (i >= 3) {
                            String str2 = Build.VERSION.SDK_INT >= 24 ? d1.u(context) : true ? "The file system on the device is in a bad state. WorkManager cannot access the app's internal data store." : "WorkManager can't be accessed from direct boot, because credential encrypted storage isn't accessible.\nDon't access or initialise WorkManager from directAware components. See https://developer.android.com/training/articles/direct-boot";
                            Logger.get().error(str, str2, e2);
                            IllegalStateException illegalStateException = new IllegalStateException(str2, e2);
                            Consumer<Throwable> initializationExceptionHandler = configuration.getInitializationExceptionHandler();
                            if (initializationExceptionHandler == null) {
                                throw illegalStateException;
                            }
                            Logger.get().debug(str, "Routing exception to the specified exception handler", illegalStateException);
                            initializationExceptionHandler.accept(illegalStateException);
                            break;
                        }
                        Logger.get().debug(str, "Retrying after " + (((long) i) * 300), e2);
                        sleep(((long) this.d) * 300);
                    }
                    Logger.get().debug(str, "Retrying after " + (((long) i) * 300), e2);
                    sleep(((long) this.d) * 300);
                } catch (SQLiteException e3) {
                    Logger.get().error(str, "Unexpected SQLite exception during migrations");
                    IllegalStateException illegalStateException2 = new IllegalStateException("Unexpected SQLite exception during migrations", e3);
                    Consumer<Throwable> initializationExceptionHandler2 = configuration.getInitializationExceptionHandler();
                    if (initializationExceptionHandler2 == null) {
                        throw illegalStateException2;
                    }
                    initializationExceptionHandler2.accept(illegalStateException2);
                }
            }
            yg2Var.c();
        } catch (Throwable th) {
            yg2Var.c();
            throw th;
        }
    }

    public boolean shouldRescheduleWorkers() {
        return this.b.g.getNeedsReschedule();
    }

    public void sleep(long j) {
        try {
            Thread.sleep(j);
        } catch (InterruptedException unused) {
        }
    }
}
