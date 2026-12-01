package defpackage;

import com.bumptech.glide.util.pool.FactoryPools;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r50 implements FactoryPools.Factory {
    public final /* synthetic */ s50 a;

    public r50(s50 s50Var) {
        this.a = s50Var;
    }

    @Override // com.bumptech.glide.util.pool.FactoryPools.Factory
    public final Object a() {
        s50 s50Var = this.a;
        return new y50(s50Var.a, s50Var.b, s50Var.c, s50Var.d, s50Var.e, s50Var.f, s50Var.g);
    }
}
