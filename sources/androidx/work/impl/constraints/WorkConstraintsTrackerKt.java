package androidx.work.impl.constraints;

import android.content.Context;
import android.net.ConnectivityManager;
import androidx.work.Logger;
import androidx.work.impl.model.WorkSpec;
import defpackage.at;
import defpackage.fn0;
import defpackage.oh;
import defpackage.pt;
import defpackage.t2;
import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class WorkConstraintsTrackerKt {
    public static final String a;

    static {
        String strTagWithPrefix = Logger.tagWithPrefix("WorkConstraintsTracker");
        strTagWithPrefix.getClass();
        a = strTagWithPrefix;
    }

    public static final NetworkRequestConstraintController NetworkRequestConstraintController(Context context) {
        context.getClass();
        Object systemService = context.getSystemService("connectivity");
        systemService.getClass();
        return new NetworkRequestConstraintController((ConnectivityManager) systemService, 0L, 2, null);
    }

    public static final fn0 listen(WorkConstraintsTracker workConstraintsTracker, WorkSpec workSpec, at atVar, OnConstraintsStateChangedListener onConstraintsStateChangedListener) {
        workConstraintsTracker.getClass();
        workSpec.getClass();
        atVar.getClass();
        onConstraintsStateChangedListener.getClass();
        return oh.a(pt.a(atVar), null, null, new t2(workConstraintsTracker, workSpec, onConstraintsStateChangedListener, (Continuation) null), 3);
    }
}
