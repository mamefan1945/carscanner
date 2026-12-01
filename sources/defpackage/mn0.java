package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class mn0 extends gj {
    public final pn0 f;

    public mn0(Continuation continuation, pn0 pn0Var) {
        super(1, continuation);
        this.f = pn0Var;
    }

    @Override // defpackage.gj
    public final String A() {
        return "AwaitContinuation";
    }

    @Override // defpackage.gj
    public final Throwable t(pn0 pn0Var) {
        Throwable thD;
        Object objG = this.f.G();
        if (!(objG instanceof on0) || (thD = ((on0) objG).d()) == null) {
            return objG instanceof sp ? ((sp) objG).cause : pn0Var.q();
        }
        return thD;
    }
}
