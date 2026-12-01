package androidx.work.impl.workers;

import android.content.Context;
import androidx.work.ListenableWorker;
import androidx.work.Logger;
import androidx.work.Worker;
import androidx.work.WorkerParameters;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.SystemIdInfoDao;
import androidx.work.impl.model.WorkNameDao;
import androidx.work.impl.model.WorkSpecDao;
import androidx.work.impl.model.WorkTagDao;
import defpackage.t10;
import defpackage.yg2;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class DiagnosticsWorker extends Worker {
    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public DiagnosticsWorker(Context context, WorkerParameters workerParameters) {
        super(context, workerParameters);
        context.getClass();
        workerParameters.getClass();
    }

    @Override // androidx.work.Worker
    public final ListenableWorker.Result doWork() {
        yg2 yg2VarB = yg2.b(getApplicationContext());
        yg2VarB.getClass();
        WorkDatabase workDatabase = yg2VarB.c;
        workDatabase.getClass();
        WorkSpecDao workSpecDaoH = workDatabase.h();
        WorkNameDao workNameDaoF = workDatabase.f();
        WorkTagDao workTagDaoI = workDatabase.i();
        SystemIdInfoDao systemIdInfoDaoE = workDatabase.e();
        List recentlyCompletedWork = workSpecDaoH.getRecentlyCompletedWork(yg2VarB.b.getClock().currentTimeMillis() - t10.MILLIS_IN_DAY);
        List runningWork = workSpecDaoH.getRunningWork();
        List allEligibleWorkSpecsForScheduling = workSpecDaoH.getAllEligibleWorkSpecsForScheduling(200);
        if (!recentlyCompletedWork.isEmpty()) {
            Logger logger = Logger.get();
            String str = DiagnosticsWorkerKt.a;
            logger.info(str, "Recently completed work:\n\n");
            Logger.get().info(str, DiagnosticsWorkerKt.a(workNameDaoF, workTagDaoI, systemIdInfoDaoE, recentlyCompletedWork));
        }
        if (!runningWork.isEmpty()) {
            Logger logger2 = Logger.get();
            String str2 = DiagnosticsWorkerKt.a;
            logger2.info(str2, "Running work:\n\n");
            Logger.get().info(str2, DiagnosticsWorkerKt.a(workNameDaoF, workTagDaoI, systemIdInfoDaoE, runningWork));
        }
        if (!allEligibleWorkSpecsForScheduling.isEmpty()) {
            Logger logger3 = Logger.get();
            String str3 = DiagnosticsWorkerKt.a;
            logger3.info(str3, "Enqueued work:\n\n");
            Logger.get().info(str3, DiagnosticsWorkerKt.a(workNameDaoF, workTagDaoI, systemIdInfoDaoE, allEligibleWorkSpecsForScheduling));
        }
        ListenableWorker.Result resultSuccess = ListenableWorker.Result.success();
        resultSuccess.getClass();
        return resultSuccess;
    }
}
