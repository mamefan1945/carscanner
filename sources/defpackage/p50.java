package defpackage;

import com.bumptech.glide.util.pool.FactoryPools;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class p50 implements FactoryPools.Factory {
    public final /* synthetic */ q50 a;

    public p50(q50 q50Var) {
        this.a = q50Var;
    }

    @Override // com.bumptech.glide.util.pool.FactoryPools.Factory
    public final Object a() {
        q50 q50Var = this.a;
        return new ow(q50Var.a, q50Var.b);
    }
}
