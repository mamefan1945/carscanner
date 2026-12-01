package defpackage;

import kotlin.coroutines.CoroutineContext;
import kotlin.coroutines.h;
import kotlinx.coroutines.flow.Flow;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract /* synthetic */ class ka0 {
    public static final Flow a(Flow flow) {
        ch chVar = ch.DROP_OLDEST;
        return flow instanceof pf0 ? b2.d((pf0) flow, null, 0, chVar, 1) : new jl(flow, null, 0, chVar, 2);
    }

    public static final Flow b(Flow flow, CoroutineContext coroutineContext) {
        if (coroutineContext.get(fn0.Key) == null) {
            if (coroutineContext.equals(h.INSTANCE)) {
                return flow;
            }
            return flow instanceof pf0 ? b2.d((pf0) flow, coroutineContext, 0, null, 6) : new jl(flow, coroutineContext, 0, null, 12);
        }
        throw new IllegalArgumentException(("Flow context cannot contain job in it. Had " + coroutineContext).toString());
    }
}
