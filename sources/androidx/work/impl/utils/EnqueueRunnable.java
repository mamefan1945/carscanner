package androidx.work.impl.utils;

import android.text.TextUtils;
import androidx.work.Configuration;
import androidx.work.ExistingWorkPolicy;
import androidx.work.Logger;
import androidx.work.WorkInfo;
import androidx.work.WorkRequest;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.Dependency;
import androidx.work.impl.model.DependencyDao;
import androidx.work.impl.model.WorkName;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.model.WorkSpecDao;
import defpackage.ar1;
import defpackage.cj;
import defpackage.mg2;
import defpackage.t31;
import defpackage.yg2;
import java.util.ArrayList;
import java.util.Collections;
import java.util.HashSet;
import java.util.Iterator;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class EnqueueRunnable {
    public static final String a = Logger.tagWithPrefix("EnqueueRunnable");

    private EnqueueRunnable() {
    }

    public static void a(mg2 mg2Var) {
        yg2 yg2Var = mg2Var.a;
        if (mg2.a(mg2Var, new HashSet())) {
            t31.a(mg2Var, "WorkContinuation has cycles (", ")");
            return;
        }
        WorkDatabase workDatabase = yg2Var.c;
        Configuration configuration = yg2Var.b;
        workDatabase.beginTransaction();
        try {
            EnqueueUtilsKt.a(workDatabase, configuration, mg2Var);
            boolean zB = b(mg2Var);
            workDatabase.setTransactionSuccessful();
            workDatabase.endTransaction();
            if (zB) {
                ar1.b(configuration, yg2Var.c, yg2Var.e);
            }
        } catch (Throwable th) {
            workDatabase.endTransaction();
            throw th;
        }
    }

    /* JADX WARN: Code duplicated, block: B:94:0x01ba  */
    public static boolean b(mg2 mg2Var) {
        boolean zB;
        boolean z;
        boolean z2;
        boolean z3;
        boolean z4;
        boolean z5;
        boolean z6;
        boolean z7;
        List<mg2> list = mg2Var.g;
        String str = a;
        if (list != null) {
            zB = false;
            for (mg2 mg2Var2 : list) {
                if (mg2Var2.h) {
                    Logger.get().warning(str, "Already enqueued work ids (" + TextUtils.join(", ", mg2Var2.e) + ")");
                } else {
                    zB |= b(mg2Var2);
                }
            }
        } else {
            zB = false;
        }
        HashSet hashSetB = mg2.b(mg2Var);
        yg2 yg2Var = mg2Var.a;
        List<WorkRequest> list2 = mg2Var.d;
        String[] strArr = (String[]) hashSetB.toArray(new String[0]);
        String str2 = mg2Var.b;
        ExistingWorkPolicy existingWorkPolicy = mg2Var.c;
        Configuration configuration = yg2Var.b;
        WorkDatabase workDatabase = yg2Var.c;
        long jCurrentTimeMillis = configuration.getClock().currentTimeMillis();
        boolean z8 = strArr != null && strArr.length > 0;
        if (z8) {
            int length = strArr.length;
            int i = 0;
            z2 = false;
            z3 = false;
            z = true;
            while (true) {
                if (i < length) {
                    String str3 = strArr[i];
                    WorkSpec workSpec = workDatabase.h().getWorkSpec(str3);
                    if (workSpec == null) {
                        Logger.get().error(str, "Prerequisite " + str3 + " doesn't exist; not enqueuing");
                    } else {
                        WorkInfo.State state = workSpec.state;
                        z &= state == WorkInfo.State.SUCCEEDED;
                        if (state == WorkInfo.State.FAILED) {
                            z3 = true;
                        } else if (state == WorkInfo.State.CANCELLED) {
                            z2 = true;
                        }
                        i++;
                    }
                }
                z7 = true;
                z6 = false;
                mg2Var.h = z7;
                return zB | z6;
            }
        }
        z = true;
        z2 = false;
        z3 = false;
        boolean zIsEmpty = TextUtils.isEmpty(str2);
        if (zIsEmpty || z8) {
            z4 = zIsEmpty;
            z5 = false;
        } else {
            List<WorkSpec.IdAndState> workSpecIdAndStatesForName = workDatabase.h().getWorkSpecIdAndStatesForName(str2);
            if (workSpecIdAndStatesForName.isEmpty()) {
                z4 = zIsEmpty;
            } else if (existingWorkPolicy == ExistingWorkPolicy.APPEND || existingWorkPolicy == ExistingWorkPolicy.APPEND_OR_REPLACE) {
                DependencyDao dependencyDaoB = workDatabase.b();
                ArrayList arrayList = new ArrayList();
                for (WorkSpec.IdAndState idAndState : workSpecIdAndStatesForName) {
                    if (!dependencyDaoB.hasDependents(idAndState.id)) {
                        WorkInfo.State state2 = idAndState.state;
                        z &= state2 == WorkInfo.State.SUCCEEDED;
                        if (state2 == WorkInfo.State.FAILED) {
                            z3 = true;
                        } else if (state2 == WorkInfo.State.CANCELLED) {
                            z2 = true;
                        }
                        arrayList.add(idAndState.id);
                    }
                    zIsEmpty = zIsEmpty;
                }
                z4 = zIsEmpty;
                List list3 = arrayList;
                list3 = arrayList;
                if (existingWorkPolicy == ExistingWorkPolicy.APPEND_OR_REPLACE && (z2 || z3)) {
                    WorkSpecDao workSpecDaoH = workDatabase.h();
                    Iterator it = workSpecDaoH.getWorkSpecIdAndStatesForName(str2).iterator();
                    while (it.hasNext()) {
                        workSpecDaoH.delete(((WorkSpec.IdAndState) it.next()).id);
                    }
                    z2 = false;
                    z3 = false;
                    list3 = Collections.EMPTY_LIST;
                }
                strArr = (String[]) list3.toArray(strArr);
                z8 = strArr.length > 0;
            } else {
                if (existingWorkPolicy == ExistingWorkPolicy.KEEP) {
                    Iterator it2 = workSpecIdAndStatesForName.iterator();
                    while (true) {
                        if (it2.hasNext()) {
                            WorkInfo.State state3 = ((WorkSpec.IdAndState) it2.next()).state;
                            if (state3 == WorkInfo.State.ENQUEUED || state3 == WorkInfo.State.RUNNING) {
                                z7 = true;
                                z6 = false;
                                mg2Var.h = z7;
                                return zB | z6;
                            }
                        }
                    }
                }
                str2.getClass();
                workDatabase.getClass();
                workDatabase.runInTransaction(new cj(workDatabase, str2, yg2Var, (byte) 0));
                WorkSpecDao workSpecDaoH2 = workDatabase.h();
                Iterator it3 = workSpecIdAndStatesForName.iterator();
                while (it3.hasNext()) {
                    workSpecDaoH2.delete(((WorkSpec.IdAndState) it3.next()).id);
                }
                z4 = zIsEmpty;
                z5 = true;
            }
            z5 = false;
        }
        for (WorkRequest workRequest : list2) {
            WorkSpec workSpec2 = workRequest.getWorkSpec();
            if (!z8 || z) {
                workSpec2.lastEnqueueTime = jCurrentTimeMillis;
            } else if (z3) {
                workSpec2.state = WorkInfo.State.FAILED;
            } else if (z2) {
                workSpec2.state = WorkInfo.State.CANCELLED;
            } else {
                workSpec2.state = WorkInfo.State.BLOCKED;
            }
            if (workSpec2.state == WorkInfo.State.ENQUEUED) {
                z5 = true;
            }
            workDatabase.h().insertWorkSpec(EnqueueUtilsKt.b(yg2Var.e, workSpec2));
            if (z8) {
                int length2 = strArr.length;
                int i2 = 0;
                while (i2 < length2) {
                    workDatabase.b().insertDependency(new Dependency(workRequest.getStringId(), strArr[i2]));
                    i2++;
                    strArr = strArr;
                }
            }
            String[] strArr2 = strArr;
            workDatabase.i().a(workRequest.getStringId(), workRequest.getTags());
            if (!z4) {
                workDatabase.f().insert(new WorkName(str2, workRequest.getStringId()));
            }
            strArr = strArr2;
        }
        z6 = z5;
        z7 = true;
        mg2Var.h = z7;
        return zB | z6;
    }
}
