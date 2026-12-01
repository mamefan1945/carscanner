package defpackage;

import android.view.View;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowInsetsCompat;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class pd2 implements sd2 {
    public final /* synthetic */ boolean a;
    public final /* synthetic */ boolean b;
    public final /* synthetic */ boolean c;
    public final /* synthetic */ gg d;

    public pd2(boolean z, boolean z2, boolean z3, gg ggVar) {
        this.a = z;
        this.b = z2;
        this.c = z3;
        this.d = ggVar;
    }

    @Override // defpackage.sd2
    public final WindowInsetsCompat a(View view, WindowInsetsCompat windowInsetsCompat, td2 td2Var) {
        if (this.a) {
            td2Var.bottom = windowInsetsCompat.getSystemWindowInsetBottom() + td2Var.bottom;
        }
        boolean zF = vd2.f(view);
        if (this.b) {
            if (zF) {
                td2Var.end = windowInsetsCompat.getSystemWindowInsetLeft() + td2Var.end;
            } else {
                td2Var.start = windowInsetsCompat.getSystemWindowInsetLeft() + td2Var.start;
            }
        }
        if (this.c) {
            if (zF) {
                td2Var.start = windowInsetsCompat.getSystemWindowInsetRight() + td2Var.start;
            } else {
                td2Var.end = windowInsetsCompat.getSystemWindowInsetRight() + td2Var.end;
            }
        }
        ViewCompat.setPaddingRelative(view, td2Var.start, td2Var.top, td2Var.end, td2Var.bottom);
        this.d.a(view, windowInsetsCompat, td2Var);
        return windowInsetsCompat;
    }
}
