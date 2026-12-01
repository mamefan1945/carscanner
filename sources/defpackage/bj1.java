package defpackage;

import java.util.List;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;
import kotlinx.coroutines.flow.SharedFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class bj1 implements SharedFlow, Flow, pf0 {
    public final /* synthetic */ SharedFlow a;
    private final fn0 job = null;

    public bj1(iu1 iu1Var) {
        this.a = iu1Var;
    }

    @Override // defpackage.pf0
    public final Flow a(CoroutineContext coroutineContext, int i, ch chVar) {
        return ju1.b(this, coroutineContext, i, chVar);
    }

    @Override // kotlinx.coroutines.flow.SharedFlow, kotlinx.coroutines.flow.Flow
    public final Object collect(FlowCollector flowCollector, Continuation continuation) {
        return this.a.collect(flowCollector, continuation);
    }

    @Override // kotlinx.coroutines.flow.SharedFlow
    public final List getReplayCache() {
        return this.a.getReplayCache();
    }
}
