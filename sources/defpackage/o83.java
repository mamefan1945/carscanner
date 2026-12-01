package defpackage;

import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class o83 extends h93 {
    public final /* synthetic */ boolean e;
    public final /* synthetic */ la3 f;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public o83(la3 la3Var, boolean z) {
        super(la3Var, true);
        this.e = z;
        this.f = la3Var;
    }

    @Override // defpackage.h93
    public final void a() {
        t23 t23Var = this.f.e;
        e03.g(t23Var);
        boolean z = this.e;
        m23 m23Var = (m23) t23Var;
        Parcel parcelG1 = m23Var.g1();
        int i = kv2.zza;
        parcelG1.writeInt(z ? 1 : 0);
        m23Var.h1(parcelG1, 39);
    }
}
