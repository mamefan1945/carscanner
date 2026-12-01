package defpackage;

import androidx.core.view.accessibility.AccessibilityNodeInfoCompat;
import androidx.work.Configuration;
import androidx.work.WorkInfo;
import androidx.work.WorkManager;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao;
import androidx.work.impl.model.WorkTagDao;
import androidx.work.impl.utils.EnqueueUtilsKt;
import java.util.Iterator;
import java.util.List;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class sh2 {
    public static final WorkManager.UpdateResult a(xd1 xd1Var, final WorkDatabase workDatabase, Configuration configuration, final List list, final WorkSpec workSpec, final Set set) {
        final String str = workSpec.id;
        final WorkSpec workSpec2 = workDatabase.h().getWorkSpec(str);
        if (workSpec2 == null) {
            jj1.h(b2.q("Worker with ", str, " doesn't exist"));
            return null;
        }
        if (workSpec2.state.isFinished()) {
            return WorkManager.UpdateResult.NOT_APPLIED;
        }
        if (workSpec2.isPeriodic() ^ workSpec.isPeriodic()) {
            StringBuilder sb = new StringBuilder("Can't update ");
            sb.append(workSpec2.isPeriodic() ? "Periodic" : "OneTime");
            sb.append(" Worker to ");
            throw new UnsupportedOperationException(b2.s(sb, workSpec.isPeriodic() ? "Periodic" : "OneTime", " Worker. Update operation must preserve worker's type."));
        }
        final boolean zG = xd1Var.g(str);
        if (!zG) {
            Iterator it = list.iterator();
            while (it.hasNext()) {
                ((xq1) it.next()).cancel(str);
            }
        }
        workDatabase.runInTransaction(new Runnable() { // from class: rh2
            @Override // java.lang.Runnable
            public final void run() {
                WorkDatabase workDatabase2 = workDatabase;
                WorkSpecDao workSpecDaoH = workDatabase2.h();
                WorkTagDao workTagDaoI = workDatabase2.i();
                WorkSpec workSpec3 = workSpec2;
                WorkInfo.State state = workSpec3.state;
                int i = workSpec3.runAttemptCount;
                long j = workSpec3.lastEnqueueTime;
                int generation = workSpec3.getGeneration() + 1;
                int periodCount = workSpec3.getPeriodCount();
                long nextScheduleTimeOverride = workSpec3.getNextScheduleTimeOverride();
                int nextScheduleTimeOverrideGeneration = workSpec3.getNextScheduleTimeOverrideGeneration();
                WorkSpec workSpec4 = workSpec;
                WorkSpec workSpecCopy = workSpec4.copy((33554430 & 1) != 0 ? workSpec4.id : null, (33554430 & 2) != 0 ? workSpec4.state : state, (33554430 & 4) != 0 ? workSpec4.workerClassName : null, workSpec4.inputMergerClassName, (33554430 & 16) != 0 ? workSpec4.input : null, workSpec4.output, workSpec4.initialDelay, workSpec4.intervalDuration, workSpec4.flexDuration, workSpec4.constraints, (33554430 & 1024) != 0 ? workSpec4.runAttemptCount : i, workSpec4.backoffPolicy, workSpec4.backoffDelayDuration, (33554430 & 8192) != 0 ? workSpec4.lastEnqueueTime : j, workSpec4.minimumRetentionDuration, workSpec4.scheduleRequestedAt, workSpec4.expedited, workSpec4.outOfQuotaPolicy, (33554430 & 262144) != 0 ? workSpec4.a : periodCount, (33554430 & AccessibilityNodeInfoCompat.ACTION_COLLAPSE) != 0 ? workSpec4.b : generation, (33554430 & AccessibilityNodeInfoCompat.ACTION_DISMISS) != 0 ? workSpec4.c : nextScheduleTimeOverride, (33554430 & AccessibilityNodeInfoCompat.ACTION_SET_TEXT) != 0 ? workSpec4.d : nextScheduleTimeOverrideGeneration, workSpec4.e, workSpec4.f, workSpec4.g);
                if (workSpec4.getNextScheduleTimeOverrideGeneration() == 1) {
                    workSpecCopy.setNextScheduleTimeOverride(workSpec4.getNextScheduleTimeOverride());
                    workSpecCopy.setNextScheduleTimeOverrideGeneration(workSpecCopy.getNextScheduleTimeOverrideGeneration() + 1);
                }
                workSpecDaoH.updateWorkSpec(EnqueueUtilsKt.b(list, workSpecCopy));
                String str2 = str;
                workTagDaoI.deleteByWorkSpecId(str2);
                workTagDaoI.a(str2, set);
                if (zG) {
                    return;
                }
                workSpecDaoH.markWorkSpecScheduled(str2, -1L);
                workDatabase2.g().delete(str2);
            }
        });
        if (!zG) {
            ar1.b(configuration, workDatabase, list);
        }
        return zG ? WorkManager.UpdateResult.APPLIED_FOR_NEXT_RUN : WorkManager.UpdateResult.APPLIED_IMMEDIATELY;
    }
}
