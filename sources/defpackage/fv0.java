package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fv0 implements i01 {
    public i01[] a;

    @Override // defpackage.i01
    public final wi1 a(Class cls) {
        for (i01 i01Var : this.a) {
            if (i01Var.b(cls)) {
                return i01Var.a(cls);
            }
        }
        gi0.i("No factory is available for message type: ".concat(cls.getName()));
        return null;
    }

    @Override // defpackage.i01
    public final boolean b(Class cls) {
        for (i01 i01Var : this.a) {
            if (i01Var.b(cls)) {
                return true;
            }
        }
        return false;
    }
}
