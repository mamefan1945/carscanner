package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ia1 extends ss {
    public boolean d;
    public /* synthetic */ Object e;
    public final /* synthetic */ ma1 f;
    public int g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ia1(ma1 ma1Var, Continuation continuation) {
        super(continuation);
        this.f = ma1Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.e = obj;
        this.g |= Integer.MIN_VALUE;
        return this.f.e(null, null, this);
    }
}
