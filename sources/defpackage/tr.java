package defpackage;

import androidx.work.ListenableWorker;
import androidx.work.impl.workers.ConstraintTrackingWorker;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tr extends ss {
    public ListenableWorker d;
    public /* synthetic */ Object e;
    public final /* synthetic */ ConstraintTrackingWorker f;
    public int g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public tr(ConstraintTrackingWorker constraintTrackingWorker, ss ssVar) {
        super(ssVar);
        this.f = constraintTrackingWorker;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.e = obj;
        this.g |= Integer.MIN_VALUE;
        return this.f.b(this);
    }
}
