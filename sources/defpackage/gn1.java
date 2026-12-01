package defpackage;

import androidx.car.app.model.CarIcon;
import androidx.car.app.model.Row;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gn1 {
    public static final gn1 ROW_CONSTRAINTS_CONSERVATIVE;
    public static final gn1 ROW_CONSTRAINTS_FULL_LIST;
    public static final gn1 ROW_CONSTRAINTS_PANE;
    public static final gn1 ROW_CONSTRAINTS_SIMPLE;
    public static final gn1 UNCONSTRAINED = new gn1(new fn1());
    public final int a;
    public final int b;
    public final boolean c;
    public final boolean d;
    public final boolean e;
    public final wj f;

    static {
        fn1 fn1Var = new fn1();
        fn1Var.d = 0;
        fn1Var.e = false;
        fn1Var.c = 1;
        fn1Var.a = true;
        fn1Var.b = false;
        ROW_CONSTRAINTS_CONSERVATIVE = new gn1(fn1Var);
        fn1 fn1Var2 = new fn1();
        fn1Var2.d = 2;
        fn1Var2.e = true;
        fn1Var2.c = 2;
        fn1Var2.b = true;
        fn1Var2.a = false;
        ROW_CONSTRAINTS_PANE = new gn1(fn1Var2);
        fn1 fn1Var3 = new fn1();
        fn1Var3.d = 0;
        fn1Var3.e = true;
        fn1Var3.c = 2;
        fn1Var3.b = true;
        fn1Var3.a = true;
        gn1 gn1Var = new gn1(fn1Var3);
        ROW_CONSTRAINTS_SIMPLE = gn1Var;
        fn1 fn1Var4 = new fn1();
        fn1Var4.a = gn1Var.e;
        fn1Var4.c = gn1Var.a;
        fn1Var4.d = gn1Var.b;
        fn1Var4.e = gn1Var.c;
        fn1Var4.f = gn1Var.f;
        fn1Var4.b = true;
        ROW_CONSTRAINTS_FULL_LIST = new gn1(fn1Var4);
    }

    public gn1(fn1 fn1Var) {
        this.e = fn1Var.a;
        this.a = fn1Var.c;
        this.b = fn1Var.d;
        this.d = fn1Var.b;
        this.c = fn1Var.e;
        this.f = fn1Var.f;
    }

    public final void a(Row row) {
        if (!this.e && row.getOnClickDelegate() != null) {
            jj1.h("A click listener is not allowed on the row");
            return;
        }
        if (!this.d && row.getToggle() != null) {
            jj1.h("A toggle is not allowed on the row");
            return;
        }
        CarIcon image = row.getImage();
        if (image != null) {
            if (!this.c) {
                jj1.h("An image is not allowed on the row");
                return;
            }
            this.f.b(image);
        }
        int size = row.getTexts().size();
        int i = this.a;
        if (size <= i) {
            return;
        }
        jj1.h(b2.j(i, "The number of lines of texts for the row exceeded the supported max of "));
    }
}
