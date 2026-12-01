package defpackage;

import androidx.work.Logger;
import androidx.work.WorkInfo;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.Preference;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao;
import androidx.work.impl.utils.IdGenerator;
import androidx.work.impl.utils.IdGeneratorKt;
import java.util.concurrent.Callable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class th2 implements Callable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ Object b;

    public /* synthetic */ th2(Object obj, byte b) {
        this.a = b;
        this.b = obj;
    }

    @Override // java.util.concurrent.Callable
    public final Object call() {
        byte b = this.a;
        boolean z = false;
        Object obj = this.b;
        switch (b) {
            case 0:
                ei2 ei2Var = (ei2) obj;
                WorkSpec workSpec = ei2Var.a;
                if (workSpec.state != WorkInfo.State.ENQUEUED) {
                    String str = gi2.a;
                    Logger.get().debug(str, workSpec.workerClassName + " is not in ENQUEUED state. Nothing more to do");
                    return Boolean.TRUE;
                }
                if ((!workSpec.isPeriodic() && !workSpec.isBackedOff()) || ei2Var.g.currentTimeMillis() >= workSpec.calculateNextRunTime()) {
                    return Boolean.FALSE;
                }
                Logger.get().debug(gi2.a, "Delaying execution for " + workSpec.workerClassName + " because it is being executed before schedule.");
                return Boolean.TRUE;
            case 1:
                ei2 ei2Var2 = (ei2) obj;
                WorkSpecDao workSpecDao = ei2Var2.j;
                String str2 = ei2Var2.c;
                if (workSpecDao.getState(str2) == WorkInfo.State.ENQUEUED) {
                    workSpecDao.setState(WorkInfo.State.RUNNING, str2);
                    workSpecDao.incrementWorkSpecRunAttemptCount(str2);
                    workSpecDao.setStopReason(str2, WorkInfo.STOP_REASON_NOT_STOPPED);
                    z = true;
                }
                return Boolean.valueOf(z);
            default:
                WorkDatabase workDatabase = ((IdGenerator) obj).a;
                Long longValue = workDatabase.c().getLongValue(IdGeneratorKt.NEXT_ALARM_MANAGER_ID_KEY);
                int iLongValue = longValue != null ? (int) longValue.longValue() : 0;
                workDatabase.c().insertPreference(new Preference(IdGeneratorKt.NEXT_ALARM_MANAGER_ID_KEY, Long.valueOf(iLongValue != Integer.MAX_VALUE ? iLongValue + 1 : 0)));
                return Integer.valueOf(iLongValue);
        }
    }
}
