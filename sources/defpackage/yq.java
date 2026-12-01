package defpackage;

import kotlin.coroutines.Continuation;
import kotlin.coroutines.CoroutineContext;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yq extends ss {
    public boolean d;
    public Object e;
    public Object f;
    public oj1 g;
    public CoroutineContext h;
    public oj1 i;
    public uq j;
    public /* synthetic */ Object k;
    public final /* synthetic */ zq l;
    public int m;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public yq(zq zqVar, Continuation continuation) {
        super(continuation);
        this.l = zqVar;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.k = obj;
        this.m |= Integer.MIN_VALUE;
        return this.l.p(false, null, this);
    }
}
