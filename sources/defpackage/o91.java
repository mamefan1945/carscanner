package defpackage;

import androidx.work.OperationKt;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o91 extends ss {
    public /* synthetic */ Object d;
    public int e;

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.d = obj;
        this.e |= Integer.MIN_VALUE;
        return OperationKt.await(null, this);
    }
}
