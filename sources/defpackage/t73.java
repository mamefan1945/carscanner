package defpackage;

import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class t73 extends h93 {
    public final /* synthetic */ String e;
    public final /* synthetic */ String f;
    public final /* synthetic */ boolean g;
    public final /* synthetic */ h23 h;
    public final /* synthetic */ la3 i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public t73(la3 la3Var, String str, String str2, boolean z, h23 h23Var) {
        super(la3Var, true);
        this.e = str;
        this.f = str2;
        this.g = z;
        this.h = h23Var;
        this.i = la3Var;
    }

    @Override // defpackage.h93
    public final void a() {
        t23 t23Var = this.i.e;
        e03.g(t23Var);
        String str = this.e;
        String str2 = this.f;
        boolean z = this.g;
        h23 h23Var = this.h;
        m23 m23Var = (m23) t23Var;
        Parcel parcelG1 = m23Var.g1();
        parcelG1.writeString(str);
        parcelG1.writeString(str2);
        int i = kv2.zza;
        parcelG1.writeInt(z ? 1 : 0);
        kv2.b(parcelG1, h23Var);
        m23Var.h1(parcelG1, 5);
    }

    @Override // defpackage.h93
    public final void b() {
        this.h.k1(null);
    }
}
