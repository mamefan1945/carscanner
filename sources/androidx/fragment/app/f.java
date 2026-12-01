package androidx.fragment.app;

import android.view.View;
import defpackage.uw1;
import defpackage.ww1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class f {
    public final f0 a;

    public f(f0 f0Var) {
        f0Var.getClass();
        this.a = f0Var;
    }

    public final boolean a() {
        ww1 ww1VarA;
        f0 f0Var = this.a;
        View view = f0Var.c.mView;
        if (view != null) {
            ww1.Companion.getClass();
            ww1VarA = uw1.a(view);
        } else {
            ww1VarA = null;
        }
        ww1 ww1Var = f0Var.a;
        if (ww1VarA == ww1Var) {
            return true;
        }
        ww1 ww1Var2 = ww1.VISIBLE;
        return (ww1VarA == ww1Var2 || ww1Var == ww1Var2) ? false : true;
    }
}
