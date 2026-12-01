package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.jvm.functions.Function1;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class cc1 extends ss {
    public String d;
    public Function1 e;
    public er f;
    public /* synthetic */ Object g;
    public final /* synthetic */ dc1 h;
    public int i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public cc1(dc1 dc1Var, Continuation continuation) {
        super(continuation);
        this.h = dc1Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.g = obj;
        this.i |= Integer.MIN_VALUE;
        return this.h.d(null, null, this);
    }
}
