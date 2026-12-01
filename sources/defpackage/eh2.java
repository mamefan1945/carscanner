package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: loaded from: classes.dex */
public final class eh2 extends ss {
    public /* synthetic */ Object d;
    public int e;
    public final /* synthetic */ wr f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public eh2(wr wrVar, Continuation continuation) {
        super(continuation);
        this.f = wrVar;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.d = obj;
        this.e |= Integer.MIN_VALUE;
        return this.f.emit(null, this);
    }
}
