package defpackage;

import android.os.IBinder;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class sv2 extends bj2 implements tv2 {
    public sv2(IBinder iBinder) {
        super(iBinder, "com.google.android.gms.ads.internal.mediation.client.IMediationAdapterListener", (byte) 5);
    }

    @Override // defpackage.tv2
    public final void E() {
        n1(i1(), 5);
    }

    @Override // defpackage.tv2
    public final void E0(String str, String str2) {
        Parcel parcelI1 = i1();
        parcelI1.writeString(str);
        parcelI1.writeString(str2);
        n1(parcelI1, 9);
    }

    @Override // defpackage.tv2
    public final void R0(int i) {
        Parcel parcelI1 = i1();
        parcelI1.writeInt(i);
        n1(parcelI1, 3);
    }

    @Override // defpackage.tv2
    public final void a() {
        n1(i1(), 1);
    }

    @Override // defpackage.tv2
    public final void d() {
        n1(i1(), 2);
    }

    @Override // defpackage.tv2
    public final void l0(j73 j73Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, j73Var);
        n1(parcelI1, 23);
    }

    @Override // defpackage.tv2
    public final void o0() {
        n1(i1(), 8);
    }

    @Override // defpackage.tv2
    public final void p0(vt2 vt2Var, String str) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, vt2Var);
        parcelI1.writeString(str);
        n1(parcelI1, 10);
    }

    @Override // defpackage.tv2
    public final void u(int i, String str) {
        Parcel parcelI1 = i1();
        parcelI1.writeInt(i);
        parcelI1.writeString(str);
        n1(parcelI1, 22);
    }

    @Override // defpackage.tv2
    public final void w() {
        n1(i1(), 6);
    }
}
