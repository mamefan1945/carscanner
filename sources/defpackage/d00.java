package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class d00 extends ss {
    public /* synthetic */ Object d;
    public final /* synthetic */ e00 e;
    public int f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public d00(e00 e00Var, Continuation continuation) {
        super(continuation);
        this.e = e00Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.d = obj;
        this.f |= Integer.MIN_VALUE;
        return this.e.emit(null, this);
    }
}
