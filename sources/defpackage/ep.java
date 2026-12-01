package defpackage;

import kotlin.coroutines.Continuation;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class ep extends ss {
    public /* synthetic */ Object d;
    public final /* synthetic */ fp e;
    public int f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public ep(fp fpVar, Continuation continuation) {
        super(continuation);
        this.e = fpVar;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.d = obj;
        this.f |= Integer.MIN_VALUE;
        return this.e.emit(null, this);
    }
}
