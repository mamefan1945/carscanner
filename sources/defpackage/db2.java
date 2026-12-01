package defpackage;

import android.view.View;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class db2 {
    public final cb2 a;
    public final bb2 b;

    public db2(cb2 cb2Var) {
        this.a = cb2Var;
        bb2 bb2Var = new bb2();
        bb2Var.a = 0;
        this.b = bb2Var;
    }

    public final View a(int i, int i2, int i3, int i4) {
        cb2 cb2Var = this.a;
        int iB = cb2Var.b();
        int iC = cb2Var.c();
        int i5 = i2 > i ? 1 : -1;
        View view = null;
        while (i != i2) {
            View viewD = cb2Var.d(i);
            int iA = cb2Var.a(viewD);
            int iE = cb2Var.e(viewD);
            bb2 bb2Var = this.b;
            bb2Var.b = iB;
            bb2Var.c = iC;
            bb2Var.d = iA;
            bb2Var.e = iE;
            if (i3 != 0) {
                bb2Var.a = i3;
                if (bb2Var.a()) {
                    return viewD;
                }
            }
            if (i4 != 0) {
                bb2Var.a = i4;
                if (bb2Var.a()) {
                    view = viewD;
                }
            }
            i += i5;
        }
        return view;
    }

    public final boolean b(View view) {
        cb2 cb2Var = this.a;
        int iB = cb2Var.b();
        int iC = cb2Var.c();
        int iA = cb2Var.a(view);
        int iE = cb2Var.e(view);
        bb2 bb2Var = this.b;
        bb2Var.b = iB;
        bb2Var.c = iC;
        bb2Var.d = iA;
        bb2Var.e = iE;
        bb2Var.a = 24579;
        return bb2Var.a();
    }
}
