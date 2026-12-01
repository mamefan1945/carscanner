package defpackage;

import android.os.Build;
import android.view.View;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class jw0 {
    public final gw0 a;
    public final fw0 b;
    public final View c;

    public jw0(fw0 fw0Var, View view) {
        int i = Build.VERSION.SDK_INT;
        this.a = i >= 34 ? new iw0() : i >= 33 ? new gw0() : null;
        this.b = fw0Var;
        this.c = view;
    }

    public final void a(boolean z) {
        gw0 gw0Var = this.a;
        if (gw0Var != null) {
            gw0Var.b(this.b, this.c, z);
        }
    }
}
