package defpackage;

import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class za0 extends ss {
    public /* synthetic */ Object d;
    public int e;
    public FlowCollector f;
    public final /* synthetic */ ab0 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public za0(ab0 ab0Var, Continuation continuation) {
        super(continuation);
        this.g = ab0Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.d = obj;
        this.e |= Integer.MIN_VALUE;
        return this.g.emit(null, this);
    }
}
