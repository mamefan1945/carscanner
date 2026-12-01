package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ja1 extends ss {
    public String d;
    public Function1 e;
    public /* synthetic */ Object f;
    public final /* synthetic */ ma1 g;
    public int h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ja1(ma1 ma1Var, Continuation continuation) {
        super(continuation);
        this.g = ma1Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.f = obj;
        this.h |= Integer.MIN_VALUE;
        return this.g.d(null, null, this);
    }
}
