package androidx.work.impl.workers;

import androidx.work.Logger;
import androidx.work.impl.constraints.ConstraintsState;
import androidx.work.impl.constraints.WorkConstraintsTracker;
import androidx.work.impl.model.WorkSpec;
import defpackage.d72;
import defpackage.my1;
import defpackage.pa0;
import defpackage.pl0;
import defpackage.qt;
import defpackage.ss;
import defpackage.xr;
import defpackage.yr;
import defpackage.zr;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ConstraintTrackingWorkerKt {
    public static final String ARGUMENT_CLASS_NAME = "androidx.work.impl.workers.ConstraintTrackingWorker.ARGUMENT_CLASS_NAME";
    public static final String a;

    static {
        String strTagWithPrefix = Logger.tagWithPrefix("ConstraintTrkngWrkr");
        strTagWithPrefix.getClass();
        a = strTagWithPrefix;
    }

    /* JADX WARN: Code duplicated, block: B:7:0x0013  */
    public static final Object a(WorkConstraintsTracker workConstraintsTracker, WorkSpec workSpec, ss ssVar) {
        yr yrVar;
        if (ssVar instanceof yr) {
            yrVar = (yr) ssVar;
            int i = yrVar.e;
            if ((i & Integer.MIN_VALUE) != 0) {
                yrVar.e = i - Integer.MIN_VALUE;
            } else {
                yrVar = new yr(ssVar);
            }
        } else {
            yrVar = new yr(ssVar);
        }
        Object objK = yrVar.d;
        qt qtVar = qt.COROUTINE_SUSPENDED;
        int i2 = yrVar.e;
        if (i2 == 0) {
            d72.y(objK);
            xr xrVar = new xr(new pa0(workConstraintsTracker.track(workSpec), new zr(workSpec, null), (byte) 1), (byte) 0);
            yrVar.e = 1;
            objK = pl0.k(xrVar, yrVar);
            if (objK == qtVar) {
                return qtVar;
            }
        } else {
            if (i2 != 1) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(objK);
        }
        return new Integer(((ConstraintsState.ConstraintsNotMet) objK).getReason());
    }
}
