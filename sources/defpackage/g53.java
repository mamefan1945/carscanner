package defpackage;

import android.os.Bundle;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class g53 extends h93 {
    public final /* synthetic */ byte e = 0;
    public final /* synthetic */ la3 f;
    public final /* synthetic */ Object g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public g53(la3 la3Var, Bundle bundle) {
        super(la3Var, true);
        this.g = bundle;
        this.f = la3Var;
    }

    @Override // defpackage.h93
    public final void a() {
        switch (this.e) {
            case 0:
                t23 t23Var = this.f.e;
                e03.g(t23Var);
                Bundle bundle = (Bundle) this.g;
                long j = this.a;
                m23 m23Var = (m23) t23Var;
                Parcel parcelG1 = m23Var.g1();
                kv2.a(parcelG1, bundle);
                parcelG1.writeLong(j);
                m23Var.h1(parcelG1, 8);
                break;
            default:
                t23 t23Var2 = this.f.e;
                e03.g(t23Var2);
                m81 m81Var = new m81((Exception) this.g);
                m81 m81Var2 = new m81(null);
                m81 m81Var3 = new m81(null);
                m23 m23Var2 = (m23) t23Var2;
                Parcel parcelG2 = m23Var2.g1();
                parcelG2.writeInt(5);
                parcelG2.writeString("Error with data collection. Data lost.");
                kv2.b(parcelG2, m81Var);
                kv2.b(parcelG2, m81Var2);
                kv2.b(parcelG2, m81Var3);
                m23Var2.h1(parcelG2, 33);
                break;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public g53(la3 la3Var, Exception exc) {
        super(la3Var, false);
        this.g = exc;
        this.f = la3Var;
    }
}
