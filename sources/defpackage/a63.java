package defpackage;

import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a63 extends h93 {
    public final /* synthetic */ byte e;
    public final /* synthetic */ String f;
    public final /* synthetic */ la3 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ a63(la3 la3Var, String str, byte b) {
        super(la3Var, true);
        this.e = b;
        this.f = str;
        this.g = la3Var;
    }

    @Override // defpackage.h93
    public final void a() {
        switch (this.e) {
            case 0:
                t23 t23Var = this.g.e;
                e03.g(t23Var);
                String str = this.f;
                long j = this.b;
                m23 m23Var = (m23) t23Var;
                Parcel parcelG1 = m23Var.g1();
                parcelG1.writeString(str);
                parcelG1.writeLong(j);
                m23Var.h1(parcelG1, 23);
                break;
            default:
                t23 t23Var2 = this.g.e;
                e03.g(t23Var2);
                String str2 = this.f;
                long j2 = this.b;
                m23 m23Var2 = (m23) t23Var2;
                Parcel parcelG2 = m23Var2.g1();
                parcelG2.writeString(str2);
                parcelG2.writeLong(j2);
                m23Var2.h1(parcelG2, 24);
                break;
        }
    }
}
