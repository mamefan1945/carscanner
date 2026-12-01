package defpackage;

import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class wx1 extends ss {
    public FlowCollector d;
    public yx1 e;
    public fn0 f;
    public Object g;
    public Object h;
    public /* synthetic */ Object i;
    public final /* synthetic */ xx1 j;
    public int k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public wx1(xx1 xx1Var, Continuation continuation) {
        super(continuation);
        this.j = xx1Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.i = obj;
        this.k |= Integer.MIN_VALUE;
        return this.j.collect(null, this);
    }
}
