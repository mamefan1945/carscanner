package defpackage;

import android.os.Bundle;
import com.google.android.play.core.tasks.zzi;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class op2 extends ko2 {
    public final int c;
    public final String d;
    public final int e;
    public final /* synthetic */ kq2 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public op2(kq2 kq2Var, zzi zziVar, int i, String str, int i2) {
        super(kq2Var, zziVar);
        this.f = kq2Var;
        this.c = i;
        this.d = str;
        this.e = i2;
    }

    @Override // defpackage.ko2
    public final void g1(Bundle bundle) {
        kq2 kq2Var = this.f;
        kq2Var.d.c(this.a);
        kq2.g.b("onError(%d), retrying notifyModuleCompleted...", Integer.valueOf(bundle.getInt("error_code")));
        int i = this.e;
        if (i > 0) {
            kq2Var.i(this.c, i - 1, this.d);
        }
    }
}
