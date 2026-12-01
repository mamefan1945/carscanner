package defpackage;

import androidx.work.WorkerParameters;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ci2 extends ss {
    public WorkerParameters d;
    public /* synthetic */ Object e;
    public final /* synthetic */ ei2 f;
    public int g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ci2(ei2 ei2Var, ss ssVar) {
        super(ssVar);
        this.f = ei2Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.e = obj;
        this.g |= Integer.MIN_VALUE;
        return this.f.c(this);
    }
}
