package defpackage;

import java.util.List;
import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;
import kotlinx.coroutines.flow.MutableStateFlow;
import kotlinx.coroutines.flow.StateFlow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class cj1 implements StateFlow, Flow, pf0 {
    public final /* synthetic */ StateFlow a;
    private final fn0 job = null;

    public cj1(MutableStateFlow mutableStateFlow) {
        this.a = mutableStateFlow;
    }

    @Override // defpackage.pf0
    public final Flow a(CoroutineContext coroutineContext, int i, ch chVar) {
        return (((i < 0 || i >= 2) && i != -2) || chVar != ch.DROP_OLDEST) ? ju1.b(this, coroutineContext, i, chVar) : this;
    }

    @Override // kotlinx.coroutines.flow.SharedFlow, kotlinx.coroutines.flow.Flow
    public final Object collect(FlowCollector flowCollector, Continuation continuation) {
        return this.a.collect(flowCollector, continuation);
    }

    @Override // kotlinx.coroutines.flow.SharedFlow
    public final List getReplayCache() {
        return this.a.getReplayCache();
    }

    @Override // kotlinx.coroutines.flow.StateFlow
    public final Object getValue() {
        return this.a.getValue();
    }
}
