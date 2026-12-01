package defpackage;

import androidx.work.impl.constraints.ConstraintsState;
import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class lg2 extends b02 implements hf0 {
    public boolean e;
    public /* synthetic */ FlowCollector f;
    public /* synthetic */ Object[] g;

    @Override // defpackage.hf0
    public final Object c(Object obj, Object obj2, Object obj3) {
        lg2 lg2Var = new lg2(3, (Continuation) obj3);
        lg2Var.f = (FlowCollector) obj;
        lg2Var.g = (Object[]) obj2;
        return lg2Var.k(w82.INSTANCE);
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        qt qtVar = qt.COROUTINE_SUSPENDED;
        boolean z = this.e;
        ConstraintsState constraintsState = null;
        if (!z) {
            d72.y(obj);
            FlowCollector flowCollector = this.f;
            for (ConstraintsState constraintsState2 : (ConstraintsState[]) this.g) {
                if (!im0.c(constraintsState2, ConstraintsState.ConstraintsMet.INSTANCE)) {
                    constraintsState = constraintsState2;
                    break;
                }
            }
            if (constraintsState == null) {
                constraintsState = ConstraintsState.ConstraintsMet.INSTANCE;
            }
            this.e = true;
            if (flowCollector.emit(constraintsState, this) == qtVar) {
                return qtVar;
            }
        } else {
            if (!z) {
                my1.k("call to 'resume' before 'invoke' with coroutine");
                return null;
            }
            d72.y(obj);
        }
        return w82.INSTANCE;
    }
}
