package defpackage;

import androidx.work.impl.workers.ConstraintTrackingWorker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qr extends ss {
    public /* synthetic */ Object d;
    public final /* synthetic */ ConstraintTrackingWorker e;
    public int f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public qr(ConstraintTrackingWorker constraintTrackingWorker, ss ssVar) {
        super(ssVar);
        this.e = constraintTrackingWorker;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.d = obj;
        this.f |= Integer.MIN_VALUE;
        return this.e.a(null, null, null, this);
    }
}
