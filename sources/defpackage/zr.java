package defpackage;

import androidx.work.Logger;
import androidx.work.impl.constraints.ConstraintsState;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.workers.ConstraintTrackingWorkerKt;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zr extends b02 implements Function2 {
    public final /* synthetic */ WorkSpec e;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public zr(WorkSpec workSpec, Continuation continuation) {
        super(2, continuation);
        this.e = workSpec;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new zr(this.e, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((zr) e((ConstraintsState) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        d72.y(obj);
        String str = ConstraintTrackingWorkerKt.a;
        Logger.get().debug(str, "Constraints changed for " + this.e);
        return w82.INSTANCE;
    }
}
