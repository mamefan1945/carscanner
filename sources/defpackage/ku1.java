package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ku1 extends m0 {
    public Continuation<? super w82> cont;
    public long index;

    @Override // defpackage.m0
    public final boolean a(k0 k0Var) {
        iu1 iu1Var = (iu1) k0Var;
        if (this.index >= 0) {
            return false;
        }
        long j = iu1Var.i;
        if (j < iu1Var.j) {
            iu1Var.j = j;
        }
        this.index = j;
        return true;
    }

    @Override // defpackage.m0
    public final Continuation[] b(k0 k0Var) {
        long j = this.index;
        this.index = -1L;
        this.cont = null;
        return ((iu1) k0Var).r(j);
    }
}
