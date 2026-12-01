package defpackage;

import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class hu1 extends ss {
    public iu1 d;
    public FlowCollector e;
    public ku1 f;
    public fn0 g;
    public /* synthetic */ Object h;
    public final /* synthetic */ iu1 i;
    public int j;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public hu1(iu1 iu1Var, Continuation continuation) {
        super(continuation);
        this.i = iu1Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.h = obj;
        this.j |= Integer.MIN_VALUE;
        return iu1.h(this.i, null, this);
    }
}
