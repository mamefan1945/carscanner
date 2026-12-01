package defpackage;

import androidx.work.ListenableWorker;
import androidx.work.impl.constraints.WorkConstraintsTracker;
import androidx.work.impl.model.WorkSpec;
import androidx.work.impl.workers.ConstraintTrackingWorker;
import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function2;
import kotlinx.coroutines.CoroutineScope;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ur extends b02 implements Function2 {
    public boolean e;
    public final /* synthetic */ ConstraintTrackingWorker f;
    public final /* synthetic */ ListenableWorker g;
    public final /* synthetic */ WorkConstraintsTracker h;
    public final /* synthetic */ WorkSpec i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ur(ConstraintTrackingWorker constraintTrackingWorker, ListenableWorker listenableWorker, WorkConstraintsTracker workConstraintsTracker, WorkSpec workSpec, Continuation continuation) {
        super(2, continuation);
        this.f = constraintTrackingWorker;
        this.g = listenableWorker;
        this.h = workConstraintsTracker;
        this.i = workSpec;
    }

    @Override // defpackage.je
    public final Continuation e(Object obj, Continuation continuation) {
        return new ur(this.f, this.g, this.h, this.i, continuation);
    }

    @Override // kotlin.jvm.functions.Function2
    public final Object invoke(Object obj, Object obj2) {
        return ((ur) e((CoroutineScope) obj, (Continuation) obj2)).k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        if (!z) {
            d72.y(obj);
            this.e = true;
            Object objA = this.f.a(this.g, this.h, this.i, this);
            return objA == qtVar ? qtVar : objA;
        }
        if (z) {
            d72.y(obj);
            return obj;
        }
        my1.k("call to 'resume' before 'invoke' with coroutine");
        return null;
    }
}
