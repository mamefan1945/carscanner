package defpackage;

import android.app.Activity;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class r93 extends h93 {
    public final /* synthetic */ byte e;
    public final /* synthetic */ Activity f;
    public final /* synthetic */ ha3 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public r93(ha3 ha3Var, Activity activity, byte b) {
        super(ha3Var.a, true);
        this.e = b;
        switch (b) {
            case 1:
                this.f = activity;
                this.g = ha3Var;
                super(ha3Var.a, true);
                break;
            case 2:
                this.f = activity;
                this.g = ha3Var;
                super(ha3Var.a, true);
                break;
            case 3:
                this.f = activity;
                this.g = ha3Var;
                super(ha3Var.a, true);
                break;
            case 4:
                this.f = activity;
                this.g = ha3Var;
                super(ha3Var.a, true);
                break;
            default:
                this.f = activity;
                this.g = ha3Var;
                break;
        }
    }

    @Override // defpackage.h93
    public final void a() {
        switch (this.e) {
            case 0:
                t23 t23Var = this.g.a.e;
                e03.g(t23Var);
                w43 w43VarA = w43.a(this.f);
                long j = this.b;
                m23 m23Var = (m23) t23Var;
                Parcel parcelG1 = m23Var.g1();
                kv2.a(parcelG1, w43VarA);
                parcelG1.writeLong(j);
                m23Var.h1(parcelG1, 51);
                break;
            case 1:
                t23 t23Var2 = this.g.a.e;
                e03.g(t23Var2);
                w43 w43VarA2 = w43.a(this.f);
                long j2 = this.b;
                m23 m23Var2 = (m23) t23Var2;
                Parcel parcelG2 = m23Var2.g1();
                kv2.a(parcelG2, w43VarA2);
                parcelG2.writeLong(j2);
                m23Var2.h1(parcelG2, 56);
                break;
            case 2:
                t23 t23Var3 = this.g.a.e;
                e03.g(t23Var3);
                w43 w43VarA3 = w43.a(this.f);
                long j3 = this.b;
                m23 m23Var3 = (m23) t23Var3;
                Parcel parcelG3 = m23Var3.g1();
                kv2.a(parcelG3, w43VarA3);
                parcelG3.writeLong(j3);
                m23Var3.h1(parcelG3, 55);
                break;
            case 3:
                t23 t23Var4 = this.g.a.e;
                e03.g(t23Var4);
                w43 w43VarA4 = w43.a(this.f);
                long j4 = this.b;
                m23 m23Var4 = (m23) t23Var4;
                Parcel parcelG4 = m23Var4.g1();
                kv2.a(parcelG4, w43VarA4);
                parcelG4.writeLong(j4);
                m23Var4.h1(parcelG4, 52);
                break;
            default:
                t23 t23Var5 = this.g.a.e;
                e03.g(t23Var5);
                w43 w43VarA5 = w43.a(this.f);
                long j5 = this.b;
                m23 m23Var5 = (m23) t23Var5;
                Parcel parcelG5 = m23Var5.g1();
                kv2.a(parcelG5, w43VarA5);
                parcelG5.writeLong(j5);
                m23Var5.h1(parcelG5, 54);
                break;
        }
    }
}
