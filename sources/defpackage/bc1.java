package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bc1 extends ss {
    public Object d;
    public Throwable e;
    public boolean f;
    public /* synthetic */ Object g;
    public final /* synthetic */ dc1 h;
    public int i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public bc1(dc1 dc1Var, Continuation continuation) {
        super(continuation);
        this.h = dc1Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.g = obj;
        this.i |= Integer.MIN_VALUE;
        return this.h.g(null, null, this);
    }
}
