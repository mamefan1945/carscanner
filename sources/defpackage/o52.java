package defpackage;

import androidx.room.PooledConnection;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o52 extends ss {
    public PooledConnection d;
    public String e;
    public String[] f;
    public int g;
    public int h;
    public /* synthetic */ Object i;
    public final /* synthetic */ s52 j;
    public int k;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public o52(s52 s52Var, ss ssVar) {
        super(ssVar);
        this.j = s52Var;
    }

    @Override // defpackage.je
    public final Object k(Object obj) {
        this.i = obj;
        this.k |= Integer.MIN_VALUE;
        return this.j.f(null, 0, this);
    }
}
