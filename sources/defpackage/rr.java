package defpackage;

import androidx.work.impl.constraints.WorkConstraintsTracker;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.workers.ConstraintTrackingWorkerKt;
import com.google.common.util.concurrent.ListenableFuture;
import java.util.concurrent.atomic.AtomicInteger;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rr extends b02 implements Function2 {
    public boolean e;
    public final /* synthetic */ WorkConstraintsTracker f;
    public final /* synthetic */ WorkSpec g;
    public final /* synthetic */ AtomicInteger h;
    public final /* synthetic */ ListenableFuture i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public rr(WorkConstraintsTracker workConstraintsTracker, WorkSpec workSpec, AtomicInteger atomicInteger, ListenableFuture listenableFuture, Continuation continuation) {
        super(2, continuation);
        this.f = workConstraintsTracker;
        this.g = workSpec;
        this.h = atomicInteger;
        this.i = listenableFuture;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new rr(this.f, this.g, this.h, this.i, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((rr) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        if (!z) {
            d72.y(obj);
            this.e = true;
            obj = ConstraintTrackingWorkerKt.a(this.f, this.g, this);
            if (obj == qtVar) {
                return qtVar;
            }
        } else {
            if (!z) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(obj);
        }
        this.h.set(((Number) obj).intValue());
        this.i.cancel(true);
        return w82.INSTANCE;
    }
}
