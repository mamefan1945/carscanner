package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class l9 extends gc0 {
    public final /* synthetic */ s9 j;
    public final /* synthetic */ v9 k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public l9(v9 v9Var, v9 v9Var2, s9 s9Var) {
        super(v9Var2);
        this.k = v9Var;
        this.j = s9Var;
    }

    @Override // defpackage.gc0
    public final pu1 b() {
        return this.j;
    }

    @Override // defpackage.gc0
    public final boolean c() {
        v9 v9Var = this.k;
        if (v9Var.getInternalPopup().a()) {
            return true;
        }
        v9Var.f.m(v9Var.getTextDirection(), v9Var.getTextAlignment());
        return true;
    }
}
