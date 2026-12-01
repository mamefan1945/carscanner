package defpackage;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes2.dex */
public final class hh extends ss {
    public /* synthetic */ Object d;
    public final /* synthetic */ ih e;
    public int f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public hh(ih ihVar, ss ssVar) {
        super(ssVar);
        this.e = ihVar;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.d = obj;
        this.f |= Integer.MIN_VALUE;
        Object objD = this.e.D(null, 0, 0L, this);
        return objD == qt.COROUTINE_SUSPENDED ? objD : new ol(objD);
    }
}
