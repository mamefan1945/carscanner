package defpackage;

import android.os.IBinder;
import android.os.Parcel;
import java.util.ArrayList;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i33 extends bj2 implements q33 {
    public i33(IBinder iBinder) {
        super(iBinder, "com.google.android.gms.ads.internal.client.IMobileAdsSettingManager", (byte) 5);
    }

    @Override // defpackage.q33
    public final void A0(m93 m93Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, m93Var);
        n1(parcelI1, 16);
    }

    @Override // defpackage.q33
    public final void F0(nb3 nb3Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, nb3Var);
        n1(parcelI1, 14);
    }

    @Override // defpackage.q33
    public final void T0(o93 o93Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, o93Var);
        n1(parcelI1, 12);
    }

    @Override // defpackage.q33
    public final void Z0(m81 m81Var) {
        Parcel parcelI1 = i1();
        parcelI1.writeString(null);
        sq2.e(parcelI1, m81Var);
        n1(parcelI1, 6);
    }

    @Override // defpackage.q33
    public final void c() {
        n1(i1(), 15);
    }

    @Override // defpackage.q33
    public final void c0(nv2 nv2Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, nv2Var);
        n1(parcelI1, 11);
    }

    @Override // defpackage.q33
    public final void d1(boolean z) {
        Parcel parcelI1 = i1();
        ClassLoader classLoader = sq2.a;
        parcelI1.writeInt(z ? 1 : 0);
        n1(parcelI1, 4);
    }

    @Override // defpackage.q33
    public final List e() {
        Parcel parcelM1 = m1(i1(), 13);
        ArrayList arrayListCreateTypedArrayList = parcelM1.createTypedArrayList(xu2.CREATOR);
        parcelM1.recycle();
        return arrayListCreateTypedArrayList;
    }

    @Override // defpackage.q33
    public final void f() {
        n1(i1(), 1);
    }

    @Override // defpackage.q33
    public final void g(boolean z) {
        Parcel parcelI1 = i1();
        ClassLoader classLoader = sq2.a;
        parcelI1.writeInt(z ? 1 : 0);
        n1(parcelI1, 17);
    }

    @Override // defpackage.q33
    public final void h0(float f) {
        Parcel parcelI1 = i1();
        parcelI1.writeFloat(f);
        n1(parcelI1, 2);
    }

    @Override // defpackage.q33
    public final void m(String str) {
        Parcel parcelI1 = i1();
        parcelI1.writeString(str);
        n1(parcelI1, 18);
    }

    @Override // defpackage.q33
    public final void n0(String str) {
        Parcel parcelI1 = i1();
        parcelI1.writeString(str);
        n1(parcelI1, 10);
    }

    @Override // defpackage.q33
    public final void w0(m81 m81Var, String str) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, m81Var);
        parcelI1.writeString(str);
        n1(parcelI1, 5);
    }
}
