package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class zl extends jn0 implements yl {
    public final bm childJob;

    public zl(pn0 pn0Var) {
        this.childJob = pn0Var;
    }

    @Override // defpackage.yl
    public final boolean b(Throwable th) {
        return l().y(th);
    }

    @Override // defpackage.yl
    public final fn0 getParent() {
        return l();
    }

    @Override // defpackage.jn0
    public final boolean m() {
        return true;
    }

    @Override // defpackage.jn0
    public final void n(Throwable th) {
        ((pn0) this.childJob).t(l());
    }
}
