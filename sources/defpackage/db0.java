package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: loaded from: classes2.dex */
public final class db0 extends ss {
    public /* synthetic */ Object d;
    public int e;
    public final /* synthetic */ na0 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public db0(na0 na0Var, Continuation continuation) {
        super(continuation);
        this.f = na0Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.d = obj;
        this.e |= Integer.MIN_VALUE;
        return this.f.emit(null, this);
    }
}
