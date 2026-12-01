package defpackage;

import android.content.Context;
import android.content.pm.PackageManager;
import android.os.Bundle;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q13 implements x23 {
    public final /* synthetic */ byte a;
    public final qw2 b;

    public /* synthetic */ q13(qw2 qw2Var, byte b) {
        this.a = b;
        this.b = qw2Var;
    }

    @Override // defpackage.x23
    /* JADX INFO: renamed from: a */
    public final Object mo70a() {
        byte b = this.a;
        qw2 qw2Var = this.b;
        switch (b) {
            case 0:
                return new h13((Context) ((qw2) qw2Var.b).b);
            case 1:
                return new y73((Context) ((qw2) qw2Var.b).b);
            case 2:
                Context context = (Context) ((qw2) qw2Var.b).b;
                wk3 wk3Var = new wk3();
                context.getPackageName();
                return wk3Var;
            default:
                Context context2 = (Context) ((qw2) qw2Var.b).b;
                try {
                    Bundle bundle = context2.getPackageManager().getApplicationInfo(context2.getPackageName(), 128).metaData;
                    if (bundle != null) {
                        return bundle.getString("local_testing_dir");
                    }
                } catch (PackageManager.NameNotFoundException unused) {
                }
                return null;
        }
    }
}
