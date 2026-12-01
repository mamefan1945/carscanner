package androidx.work.impl.utils;

import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.Preference;
import androidx.work.impl.utils.IdGeneratorKt;
import defpackage.th2;
import java.util.concurrent.Callable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class IdGenerator {
    public final WorkDatabase a;

    public IdGenerator(WorkDatabase workDatabase) {
        this.a = workDatabase;
    }

    public final int nextAlarmManagerId() {
        Object objRunInTransaction = this.a.runInTransaction(new th2(this, (byte) 2));
        objRunInTransaction.getClass();
        return ((Number) objRunInTransaction).intValue();
    }

    public final int nextJobSchedulerIdWithRange(final int i, final int i2) {
        Object objRunInTransaction = this.a.runInTransaction((Callable<Object>) new Callable() { // from class: uj0
            @Override // java.util.concurrent.Callable
            public final Object call() {
                WorkDatabase workDatabase = this.a.a;
                Long longValue = workDatabase.c().getLongValue(IdGeneratorKt.NEXT_JOB_SCHEDULER_ID_KEY);
                int iLongValue = longValue != null ? (int) longValue.longValue() : 0;
                workDatabase.c().insertPreference(new Preference(IdGeneratorKt.NEXT_JOB_SCHEDULER_ID_KEY, Long.valueOf(iLongValue != Integer.MAX_VALUE ? iLongValue + 1 : 0)));
                int i3 = i;
                if (i3 > iLongValue || iLongValue > i2) {
                    workDatabase.c().insertPreference(new Preference(IdGeneratorKt.NEXT_JOB_SCHEDULER_ID_KEY, Long.valueOf(i3 + 1)));
                    iLongValue = i3;
                }
                return Integer.valueOf(iLongValue);
            }
        });
        objRunInTransaction.getClass();
        return ((Number) objRunInTransaction).intValue();
    }
}
