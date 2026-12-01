package defpackage;

import android.os.Bundle;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c53 extends h93 {
    public final /* synthetic */ byte e;
    public final /* synthetic */ String f;
    public final /* synthetic */ String g;
    public final /* synthetic */ la3 h;
    public final /* synthetic */ Object i;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public c53(la3 la3Var, w43 w43Var, String str, String str2) {
        super(la3Var, true);
        this.e = (byte) 3;
        this.i = w43Var;
        this.f = str;
        this.g = str2;
        this.h = la3Var;
    }

    @Override // defpackage.h93
    public final void a() {
        switch (this.e) {
            case 0:
                t23 t23Var = this.h.e;
                e03.g(t23Var);
                Object obj = this.i;
                String str = this.f;
                String str2 = this.g;
                m81 m81Var = new m81(obj);
                long j = this.a;
                m23 m23Var = (m23) t23Var;
                Parcel parcelG1 = m23Var.g1();
                parcelG1.writeString(str);
                parcelG1.writeString(str2);
                kv2.b(parcelG1, m81Var);
                parcelG1.writeInt(1);
                parcelG1.writeLong(j);
                m23Var.h1(parcelG1, 4);
                break;
            case 1:
                t23 t23Var2 = this.h.e;
                e03.g(t23Var2);
                String str3 = this.f;
                String str4 = this.g;
                Bundle bundle = (Bundle) this.i;
                m23 m23Var2 = (m23) t23Var2;
                Parcel parcelG2 = m23Var2.g1();
                parcelG2.writeString(str3);
                parcelG2.writeString(str4);
                kv2.a(parcelG2, bundle);
                m23Var2.h1(parcelG2, 9);
                break;
            case 2:
                t23 t23Var3 = this.h.e;
                e03.g(t23Var3);
                String str5 = this.f;
                String str6 = this.g;
                h23 h23Var = (h23) this.i;
                m23 m23Var3 = (m23) t23Var3;
                Parcel parcelG3 = m23Var3.g1();
                parcelG3.writeString(str5);
                parcelG3.writeString(str6);
                kv2.b(parcelG3, h23Var);
                m23Var3.h1(parcelG3, 10);
                break;
            default:
                t23 t23Var4 = this.h.e;
                e03.g(t23Var4);
                w43 w43Var = (w43) this.i;
                String str7 = this.f;
                String str8 = this.g;
                long j2 = this.a;
                m23 m23Var4 = (m23) t23Var4;
                Parcel parcelG4 = m23Var4.g1();
                kv2.a(parcelG4, w43Var);
                parcelG4.writeString(str7);
                parcelG4.writeString(str8);
                parcelG4.writeLong(j2);
                m23Var4.h1(parcelG4, 50);
                break;
        }
    }

    @Override // defpackage.h93
    public void b() {
        switch (this.e) {
            case 2:
                ((h23) this.i).k1(null);
                break;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ c53(la3 la3Var, String str, String str2, Object obj, byte b) {
        super(la3Var, true);
        this.e = b;
        this.f = str;
        this.g = str2;
        this.i = obj;
        this.h = la3Var;
    }
}
