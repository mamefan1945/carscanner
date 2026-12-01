package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class wl1 extends jn0 {
    public final mn0 d;

    public wl1(mn0 mn0Var) {
        this.d = mn0Var;
    }

    @Override // defpackage.jn0
    public final boolean m() {
        return false;
    }

    @Override // defpackage.jn0
    public final void n(Throwable th) {
        Object objG = l().G();
        boolean z = objG instanceof sp;
        mn0 mn0Var = this.d;
        if (z) {
            mn0Var.resumeWith(d72.h(((sp) objG).cause));
        } else {
            mn0Var.resumeWith(qn0.a(objG));
        }
    }
}
