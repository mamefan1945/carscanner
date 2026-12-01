package defpackage;

import kotlin.coroutines.Continuation;
import kotlinx.coroutines.flow.FlowCollector;

/* JADX INFO: loaded from: classes2.dex */
public final class oa0 extends ss {
    public /* synthetic */ Object d;
    public int e;
    public final /* synthetic */ pa0 f;
    public FlowCollector g;
    public Throwable h;
    public int i;
    public int j;
    public long k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public oa0(pa0 pa0Var, Continuation continuation) {
        super(continuation);
        this.f = pa0Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.d = obj;
        this.e |= Integer.MIN_VALUE;
        return this.f.collect(null, this);
    }
}
