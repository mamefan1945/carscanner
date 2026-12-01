package defpackage;

import androidx.work.impl.WorkDatabase;
import kotlin.jvm.functions.Function0;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final /* synthetic */ class bj implements Function0 {
    public final /* synthetic */ byte a = 1;
    public final /* synthetic */ String b;
    public final /* synthetic */ yg2 c;

    public /* synthetic */ bj(yg2 yg2Var, String str) {
        this.c = yg2Var;
        this.b = str;
    }

    @Override // kotlin.jvm.functions.Function0
    public final Object invoke() {
        byte b = this.a;
        yg2 yg2Var = this.c;
        String str = this.b;
        switch (b) {
            case 0:
                WorkDatabase workDatabase = yg2Var.c;
                workDatabase.getClass();
                workDatabase.runInTransaction(new cj(workDatabase, str, yg2Var, (byte) 1));
                ar1.b(yg2Var.b, workDatabase, yg2Var.e);
                break;
            default:
                WorkDatabase workDatabase2 = yg2Var.c;
                workDatabase2.getClass();
                workDatabase2.runInTransaction(new cj(workDatabase2, str, yg2Var, (byte) 0));
                ar1.b(yg2Var.b, workDatabase2, yg2Var.e);
                break;
        }
        return w82.INSTANCE;
    }

    public /* synthetic */ bj(String str, yg2 yg2Var) {
        this.b = str;
        this.c = yg2Var;
    }
}
