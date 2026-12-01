package androidx.work.impl.utils;

import androidx.work.Logger;
import androidx.work.WorkInfo;
import androidx.work.impl.WorkDatabase;
import androidx.work.impl.model.DependencyDao;
import androidx.work.impl.model.WorkSpecDao;
import defpackage.ap;
import defpackage.ei2;
import defpackage.vo;
import defpackage.xd1;
import defpackage.xq1;
import defpackage.yg2;
import java.util.ArrayList;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class CancelWorkRunnable {
    public static final void a(yg2 yg2Var, String str) {
        ei2 ei2VarC;
        WorkDatabase workDatabase = yg2Var.c;
        workDatabase.getClass();
        WorkSpecDao workSpecDaoH = workDatabase.h();
        DependencyDao dependencyDaoB = workDatabase.b();
        ArrayList arrayListK = vo.k(str);
        while (!arrayListK.isEmpty()) {
            String str2 = (String) ap.C(arrayListK);
            WorkInfo.State state = workSpecDaoH.getState(str2);
            if (state != WorkInfo.State.SUCCEEDED && state != WorkInfo.State.FAILED) {
                workSpecDaoH.setCancelledState(str2);
            }
            arrayListK.addAll(dependencyDaoB.getDependentWorkIds(str2));
        }
        xd1 xd1Var = yg2Var.f;
        xd1Var.getClass();
        synchronized (xd1Var.k) {
            Logger.get().debug(xd1.l, "Processor cancelling " + str);
            xd1Var.i.add(str);
            ei2VarC = xd1Var.c(str);
        }
        xd1.f(str, ei2VarC, 1);
        Iterator it = yg2Var.e.iterator();
        while (it.hasNext()) {
            ((xq1) it.next()).cancel(str);
        }
    }
}
