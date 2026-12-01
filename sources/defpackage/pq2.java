package defpackage;

import android.content.Context;
import android.content.pm.PackageManager;
import android.os.Bundle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pq2 implements x23 {
    public final /* synthetic */ byte a;
    public final qw2 b;
    public final x23 c;
    public final x23 d;

    public /* synthetic */ pq2(qw2 qw2Var, x23 x23Var, x23 x23Var2, byte b) {
        this.a = b;
        this.b = qw2Var;
        this.c = x23Var;
        this.d = x23Var2;
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public final Object mo70a() {
        String string;
        byte b = this.a;
        x23 x23Var = this.d;
        x23 x23Var2 = this.c;
        qw2 qw2Var = this.b;
        switch (b) {
            case 0:
                return new kq2((Context) ((qw2) qw2Var.b).b, (j23) x23Var2.mo70a(), (u73) x23Var.mo70a());
            default:
                Context context = (Context) ((qw2) qw2Var.b).b;
                q23 q23VarB = q23.b(x23Var2);
                q23 q23VarB2 = q23.b(x23Var);
                try {
                    Bundle bundle = context.getPackageManager().getApplicationInfo(context.getPackageName(), 128).metaData;
                    string = bundle == null ? null : bundle.getString("local_testing_dir");
                } catch (PackageManager.NameNotFoundException unused) {
                }
                zm3 zm3Var = string == null ? (zm3) q23VarB.mo70a() : (zm3) q23VarB2.mo70a();
                vo.t(zm3Var);
                return zm3Var;
        }
    }
}
