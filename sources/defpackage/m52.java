package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class m52 extends ss {
    public pm0 d;
    public int[] e;
    public /* synthetic */ Object f;
    public final /* synthetic */ s52 g;
    public int h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public m52(s52 s52Var, Continuation continuation) {
        super(continuation);
        this.g = s52Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.f = obj;
        this.h |= Integer.MIN_VALUE;
        return this.g.c(null, null, null, this);
    }
}
