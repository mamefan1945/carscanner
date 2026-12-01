package defpackage;

import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class rs1 implements FlowCollector {
    public final qs1 a;

    public rs1(ae1 ae1Var) {
        this.a = ae1Var;
    }

    @Override // kotlinx.coroutines.flow.FlowCollector
    public final Object emit(Object obj, Continuation continuation) {
        Object objK = this.a.k(obj, continuation);
        return objK == qt.COROUTINE_SUSPENDED ? objK : w82.INSTANCE;
    }
}
