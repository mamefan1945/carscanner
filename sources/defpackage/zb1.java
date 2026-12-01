package defpackage;

import androidx.room.Transactor;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zb1 extends ss {
    public Transactor.SQLiteTransactionType d;
    public er e;
    public /* synthetic */ Object f;
    public final /* synthetic */ dc1 g;
    public int h;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public zb1(dc1 dc1Var, ss ssVar) {
        super(ssVar);
        this.g = dc1Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.f = obj;
        this.h |= Integer.MIN_VALUE;
        return this.g.e(null, this);
    }
}
