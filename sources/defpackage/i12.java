package defpackage;

import android.graphics.Typeface;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i12 extends ml1 {
    public final /* synthetic */ l12 a;
    public final /* synthetic */ k12 b;

    public i12(k12 k12Var, l12 l12Var) {
        this.b = k12Var;
        this.a = l12Var;
    }

    @Override // defpackage.ml1
    public final void b(int i) {
        this.b.d = true;
        this.a.a(i);
    }

    @Override // defpackage.ml1
    public final void c(Typeface typeface) {
        k12 k12Var = this.b;
        Typeface typefaceCreate = Typeface.create(typeface, k12Var.textStyle);
        k12Var.e = typefaceCreate;
        k12Var.d = true;
        this.a.b(typefaceCreate, false);
    }
}
