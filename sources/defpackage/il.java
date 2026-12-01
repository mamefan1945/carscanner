package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.d;
import kotlin.coroutines.e;
import kotlinx.coroutines.flow.Flow;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public abstract class il extends fl {
    protected final Flow<Object> flow;

    public il(Flow flow, CoroutineContext coroutineContext, int i, ch chVar) {
        super(coroutineContext, i, chVar);
        this.flow = flow;
    }

    @Override // defpackage.fl, kotlinx.coroutines.flow.Flow
    public final Object collect(FlowCollector flowCollector, Continuation continuation) throws Throwable {
        if (this.capacity == -3) {
            CoroutineContext context = continuation.getContext();
            CoroutineContext coroutineContext = this.context;
            byte b = 0;
            CoroutineContext coroutineContextPlus = !((Boolean) coroutineContext.fold(Boolean.FALSE, new ip((byte) 2))).booleanValue() ? context.plus(coroutineContext) : ys.a(context, coroutineContext, false);
            if (im0.c(coroutineContextPlus, context)) {
                Object objCollect = ((jl) this).flow.collect(flowCollector, continuation);
                qt qtVar = qt.COROUTINE_SUSPENDED;
                if (objCollect != qtVar) {
                    objCollect = w82.INSTANCE;
                }
                return objCollect == qtVar ? objCollect : w82.INSTANCE;
            }
            d dVar = e.Key;
            if (im0.c(coroutineContextPlus.get(dVar), context.get(dVar))) {
                CoroutineContext context2 = continuation.getContext();
                if (!(flowCollector instanceof rs1) && !(flowCollector instanceof d71)) {
                    flowCollector = new e00(flowCollector, context2);
                }
                Object objL = uy1.l(coroutineContextPlus, flowCollector, b22.b(coroutineContextPlus), new hl(this, (Continuation) null, b), continuation);
                return objL == qt.COROUTINE_SUSPENDED ? objL : w82.INSTANCE;
            }
        }
        Object objCollect2 = super.collect(flowCollector, continuation);
        return objCollect2 == qt.COROUTINE_SUSPENDED ? objCollect2 : w82.INSTANCE;
    }

    @Override // defpackage.fl
    public final String toString() {
        return this.flow + " -> " + super.toString();
    }
}
