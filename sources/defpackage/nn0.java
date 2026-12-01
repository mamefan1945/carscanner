package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class nn0 extends jn0 {
    public final pn0 d;
    public final on0 e;
    public final zl f;
    public final Object g;

    public nn0(pn0 pn0Var, on0 on0Var, zl zlVar, Object obj) {
        this.d = pn0Var;
        this.e = on0Var;
        this.f = zlVar;
        this.g = obj;
    }

    @Override // defpackage.jn0
    public final boolean m() {
        return false;
    }

    @Override // defpackage.jn0
    public final void n(Throwable th) {
        zl zlVar = this.f;
        zl zlVarP = pn0.P(zlVar);
        pn0 pn0Var = this.d;
        on0 on0Var = this.e;
        Object obj = this.g;
        if (zlVarP == null || !pn0Var.Y(on0Var, zlVarP, obj)) {
            on0Var.a.d(new qs0(2), 2);
            zl zlVarP2 = pn0.P(zlVar);
            if (zlVarP2 == null || !pn0Var.Y(on0Var, zlVarP2, obj)) {
                pn0Var.p(pn0Var.B(on0Var, obj));
            }
        }
    }
}
