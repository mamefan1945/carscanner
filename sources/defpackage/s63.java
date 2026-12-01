package defpackage;

import android.os.Parcel;
import java.util.Objects;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class s63 extends h93 {
    public final /* synthetic */ byte e;
    public final /* synthetic */ h23 f;
    public final /* synthetic */ la3 g;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public s63(la3 la3Var, h23 h23Var) {
        super(la3Var, true);
        this.e = (byte) 2;
        this.f = h23Var;
        Objects.requireNonNull(la3Var);
        this.g = la3Var;
    }

    @Override // defpackage.h93
    public final void a() {
        switch (this.e) {
            case 0:
                t23 t23Var = this.g.e;
                e03.g(t23Var);
                h23 h23Var = this.f;
                m23 m23Var = (m23) t23Var;
                Parcel parcelG1 = m23Var.g1();
                kv2.b(parcelG1, h23Var);
                m23Var.h1(parcelG1, 21);
                break;
            case 1:
                t23 t23Var2 = this.g.e;
                e03.g(t23Var2);
                h23 h23Var2 = this.f;
                m23 m23Var2 = (m23) t23Var2;
                Parcel parcelG2 = m23Var2.g1();
                kv2.b(parcelG2, h23Var2);
                m23Var2.h1(parcelG2, 19);
                break;
            case 2:
                t23 t23Var3 = this.g.e;
                e03.g(t23Var3);
                h23 h23Var3 = this.f;
                m23 m23Var3 = (m23) t23Var3;
                Parcel parcelG3 = m23Var3.g1();
                kv2.b(parcelG3, h23Var3);
                m23Var3.h1(parcelG3, 22);
                break;
            case 3:
                t23 t23Var4 = this.g.e;
                e03.g(t23Var4);
                h23 h23Var4 = this.f;
                m23 m23Var4 = (m23) t23Var4;
                Parcel parcelG4 = m23Var4.g1();
                kv2.b(parcelG4, h23Var4);
                m23Var4.h1(parcelG4, 16);
                break;
            default:
                t23 t23Var5 = this.g.e;
                e03.g(t23Var5);
                h23 h23Var5 = this.f;
                m23 m23Var5 = (m23) t23Var5;
                Parcel parcelG5 = m23Var5.g1();
                kv2.b(parcelG5, h23Var5);
                m23Var5.h1(parcelG5, 17);
                break;
        }
    }

    @Override // defpackage.h93
    public final void b() {
        byte b = this.e;
        h23 h23Var = this.f;
        switch (b) {
            case 0:
                h23Var.k1(null);
                break;
            case 1:
                h23Var.k1(null);
                break;
            case 2:
                h23Var.k1(null);
                break;
            case 3:
                h23Var.k1(null);
                break;
            default:
                h23Var.k1(null);
                break;
        }
    }

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public /* synthetic */ s63(la3 la3Var, h23 h23Var, byte b) {
        super(la3Var, true);
        this.e = b;
        this.f = h23Var;
        this.g = la3Var;
    }
}
