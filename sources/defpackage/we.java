package defpackage;

import android.net.ConnectivityManager;
import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.room.BaseRoomConnectionManager;
import androidx.room.RoomDatabase;
import androidx.sqlite.SQLite;
import androidx.sqlite.SQLiteConnection;
import androidx.work.Configuration;
import androidx.work.Data;
import androidx.work.ExistingWorkPolicy;
import androidx.work.Logger;
import androidx.work.PeriodicWorkRequest;
import androidx.work.WorkInfo;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.constraints.WorkConstraintsTrackerKt;
import androidx.work.impl.constraints.b;
import androidx.work.impl.model.WorkProgress;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao;
import androidx.work.impl.utils.EnqueueRunnable;
import androidx.work.impl.utils.WorkProgressUpdater;
import java.util.List;
import java.util.UUID;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class we implements Function0 {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;
    public final /* synthetic */ Object c;
    public final /* synthetic */ Object d;

    public /* synthetic */ we(yg2 yg2Var, String str, PeriodicWorkRequest periodicWorkRequest) {
        this.a = (byte) 3;
        this.b = yg2Var;
        this.d = str;
        this.c = periodicWorkRequest;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() throws Exception {
        byte b = this.a;
        Object obj = this.c;
        Object obj2 = this.d;
        Object obj3 = this.b;
        SQLiteConnection sQLiteConnectionOpen = null;
        switch (b) {
            case 0:
                BaseRoomConnectionManager baseRoomConnectionManager = (BaseRoomConnectionManager) obj3;
                BaseRoomConnectionManager.DriverWrapper driverWrapper = (BaseRoomConnectionManager.DriverWrapper) obj;
                String str = (String) obj2;
                if (baseRoomConnectionManager.b) {
                    my1.k("Recursive database initialization detected. Did you try to use the database instance during initialization? Maybe in one of the callbacks?");
                } else {
                    sQLiteConnectionOpen = driverWrapper.a.open(str);
                    if (baseRoomConnectionManager.a) {
                        BaseRoomConnectionManager.a(sQLiteConnectionOpen);
                        if (baseRoomConnectionManager.getConfiguration().journalMode == RoomDatabase.JournalMode.WRITE_AHEAD_LOGGING) {
                            SQLite.execSQL(sQLiteConnectionOpen, "PRAGMA synchronous = NORMAL");
                        } else {
                            SQLite.execSQL(sQLiteConnectionOpen, "PRAGMA synchronous = FULL");
                        }
                        baseRoomConnectionManager.getOpenDelegate().onOpen(sQLiteConnectionOpen);
                    } else {
                        try {
                            baseRoomConnectionManager.b = true;
                            baseRoomConnectionManager.b(sQLiteConnectionOpen);
                        } finally {
                            baseRoomConnectionManager.b = false;
                        }
                    }
                }
                return sQLiteConnectionOpen;
            case 1:
                ConnectivityManager connectivityManager = (ConnectivityManager) obj;
                b bVar = (b) obj2;
                if (((mj1) obj3).element) {
                    Logger.get().debug(WorkConstraintsTrackerKt.a, "NetworkRequestConstraintController unregister callback");
                    connectivityManager.unregisterNetworkCallback(bVar);
                }
                return w82.INSTANCE;
            case 2:
                UUID uuid = (UUID) obj;
                Data data = (Data) obj2;
                String str2 = WorkProgressUpdater.c;
                String string = uuid.toString();
                Logger logger = Logger.get();
                String str3 = WorkProgressUpdater.c;
                logger.debug(str3, "Updating progress for " + uuid + " (" + data + ")");
                WorkDatabase workDatabase = ((WorkProgressUpdater) obj3).a;
                workDatabase.beginTransaction();
                try {
                    WorkSpec workSpec = workDatabase.h().getWorkSpec(string);
                    if (workSpec == null) {
                        throw new IllegalStateException("Calls to setProgressAsync() must complete before a ListenableWorker signals completion of work by returning an instance of Result.");
                    }
                    if (workSpec.state == WorkInfo.State.RUNNING) {
                        workDatabase.g().insert(new WorkProgress(string, data));
                    } else {
                        Logger.get().warning(str3, "Ignoring setProgressAsync(...). WorkSpec (" + string + ") is not in a RUNNING state.");
                    }
                    workDatabase.setTransactionSuccessful();
                    workDatabase.endTransaction();
                    return null;
                } catch (Throwable th) {
                    try {
                        Logger.get().error(str3, "Error updating Worker progress", th);
                        throw th;
                    } catch (Throwable th2) {
                        workDatabase.endTransaction();
                        throw th2;
                    }
                }
            default:
                yg2 yg2Var = (yg2) obj3;
                String str4 = (String) obj2;
                PeriodicWorkRequest periodicWorkRequest = (PeriodicWorkRequest) obj;
                WorkDatabase workDatabase2 = yg2Var.c;
                WorkSpecDao workSpecDaoH = workDatabase2.h();
                List workSpecIdAndStatesForName = workSpecDaoH.getWorkSpecIdAndStatesForName(str4);
                if (workSpecIdAndStatesForName.size() > 1) {
                    gi0.i("Can't apply UPDATE policy to the chains of work.");
                    return null;
                }
                WorkSpec.IdAndState idAndState = (WorkSpec.IdAndState) uo.H(workSpecIdAndStatesForName);
                if (idAndState == null) {
                    EnqueueRunnable.a(new mg2(yg2Var, str4, ExistingWorkPolicy.KEEP, vo.h(periodicWorkRequest), null));
                    return w82.INSTANCE;
                }
                WorkSpec workSpec2 = workSpecDaoH.getWorkSpec(idAndState.id);
                if (workSpec2 == null) {
                    my1.l("WorkSpec with ", idAndState.id, ", that matches a name \"", str4, "\", wasn't found");
                    return null;
                }
                if (!workSpec2.isPeriodic()) {
                    gi0.i("Can't update OneTimeWorker to Periodic Worker. Update operation must preserve worker's type.");
                    return null;
                }
                if (idAndState.state == WorkInfo.State.CANCELLED) {
                    workSpecDaoH.delete(idAndState.id);
                    EnqueueRunnable.a(new mg2(yg2Var, str4, ExistingWorkPolicy.KEEP, vo.h(periodicWorkRequest), null));
                    return w82.INSTANCE;
                }
                WorkSpec workSpec3 = periodicWorkRequest.getWorkSpec();
                WorkSpec workSpecCopy = workSpec3.copy((33554430 & 1) != 0 ? workSpec3.id : idAndState.id, (33554430 & 2) != 0 ? workSpec3.state : null, (33554430 & 4) != 0 ? workSpec3.workerClassName : null, workSpec3.inputMergerClassName, (33554430 & 16) != 0 ? workSpec3.input : null, workSpec3.output, workSpec3.initialDelay, workSpec3.intervalDuration, workSpec3.flexDuration, workSpec3.constraints, (33554430 & 1024) != 0 ? workSpec3.runAttemptCount : 0, workSpec3.backoffPolicy, workSpec3.backoffDelayDuration, (33554430 & 8192) != 0 ? workSpec3.lastEnqueueTime : 0L, workSpec3.minimumRetentionDuration, workSpec3.scheduleRequestedAt, workSpec3.expedited, workSpec3.outOfQuotaPolicy, (33554430 & 262144) != 0 ? workSpec3.a : 0, (33554430 & AccessibilityNodeInfoCompat.ACTION_COLLAPSE) != 0 ? workSpec3.b : 0, (33554430 & AccessibilityNodeInfoCompat.ACTION_DISMISS) != 0 ? workSpec3.c : 0L, (33554430 & AccessibilityNodeInfoCompat.ACTION_SET_TEXT) != 0 ? workSpec3.d : 0, workSpec3.e, workSpec3.f, workSpec3.g);
                xd1 xd1Var = yg2Var.f;
                xd1Var.getClass();
                workDatabase2.getClass();
                Configuration configuration = yg2Var.b;
                configuration.getClass();
                List list = yg2Var.e;
                list.getClass();
                sh2.a(xd1Var, workDatabase2, configuration, list, workSpecCopy, periodicWorkRequest.getTags());
                return w82.INSTANCE;
        }
    }

    public /* synthetic */ we(Object obj, Object obj2, Object obj3, byte b) {
        this.a = b;
        this.b = obj;
        this.c = obj2;
        this.d = obj3;
    }
}
