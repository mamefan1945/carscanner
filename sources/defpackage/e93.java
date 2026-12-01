package defpackage;

import android.os.Bundle;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class e93 extends h93 {
    public final /* synthetic */ Long e;
    public final /* synthetic */ String f;
    public final /* synthetic */ String g;
    public final /* synthetic */ Bundle h;
    public final /* synthetic */ boolean i;
    public final /* synthetic */ la3 j;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public e93(la3 la3Var, Long l, String str, String str2, Bundle bundle, boolean z) {
        super(la3Var, true);
        this.e = l;
        this.f = str;
        this.g = str2;
        this.h = bundle;
        this.i = z;
        this.j = la3Var;
    }

    @Override // defpackage.h93
    public final void a() {
        Long l = this.e;
        long jLongValue = l == null ? this.a : l.longValue();
        t23 t23Var = this.j.e;
        e03.g(t23Var);
        String str = this.f;
        String str2 = this.g;
        Bundle bundle = this.h;
        boolean z = this.i;
        m23 m23Var = (m23) t23Var;
        Parcel parcelG1 = m23Var.g1();
        parcelG1.writeString(str);
        parcelG1.writeString(str2);
        kv2.a(parcelG1, bundle);
        parcelG1.writeInt(1);
        parcelG1.writeInt(z ? 1 : 0);
        parcelG1.writeLong(jLongValue);
        m23Var.h1(parcelG1, 2);
    }
}
