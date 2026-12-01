package defpackage;

import androidx.work.impl.WorkDatabase;
import androidx.work.impl.utils.CancelWorkRunnable;
import java.util.Iterator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class cj implements Runnable {
    public final /* synthetic */ byte a;
    public final /* synthetic */ WorkDatabase b;
    public final /* synthetic */ String c;
    public final /* synthetic */ yg2 d;

    public /* synthetic */ cj(WorkDatabase workDatabase, String str, yg2 yg2Var, byte b) {
        this.a = b;
        this.b = workDatabase;
        this.c = str;
        this.d = yg2Var;
    }

    @Override // java.lang.Runnable
    public final void run() {
        byte b = this.a;
        yg2 yg2Var = this.d;
        String str = this.c;
        WorkDatabase workDatabase = this.b;
        switch (b) {
            case 0:
                Iterator it = workDatabase.h().getUnfinishedWorkWithName(str).iterator();
                while (it.hasNext()) {
                    CancelWorkRunnable.a(yg2Var, (String) it.next());
                }
                break;
            default:
                Iterator it2 = workDatabase.h().getUnfinishedWorkWithTag(str).iterator();
                while (it2.hasNext()) {
                    CancelWorkRunnable.a(yg2Var, (String) it2.next());
                }
                break;
        }
    }
}
