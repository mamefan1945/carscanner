package defpackage;

import android.os.IBinder;
import android.os.Parcel;
import com.google.android.gms.dynamic.IObjectWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qt2 extends bj2 implements rt2 {
    public qt2(IBinder iBinder) {
        super(iBinder, "com.google.android.gms.ads.internal.formats.client.INativeAdViewDelegate", (byte) 5);
    }

    @Override // defpackage.rt2
    public final IObjectWrapper A(String str) {
        Parcel parcelI1 = i1();
        parcelI1.writeString(str);
        return kr2.c(m1(parcelI1, 2));
    }

    @Override // defpackage.rt2
    public final void K0(m81 m81Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, m81Var);
        n1(parcelI1, 6);
    }

    @Override // defpackage.rt2
    public final void Y(m81 m81Var, String str) {
        Parcel parcelI1 = i1();
        parcelI1.writeString(str);
        sq2.e(parcelI1, m81Var);
        n1(parcelI1, 1);
    }

    @Override // defpackage.rt2
    public final void Z(IObjectWrapper iObjectWrapper) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, iObjectWrapper);
        n1(parcelI1, 3);
    }

    @Override // defpackage.rt2
    public final void b() {
        n1(i1(), 4);
    }

    @Override // defpackage.rt2
    public final void e0(m81 m81Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, m81Var);
        n1(parcelI1, 9);
    }

    @Override // defpackage.rt2
    public final void f0(m81 m81Var, int i) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, m81Var);
        parcelI1.writeInt(i);
        n1(parcelI1, 5);
    }

    @Override // defpackage.rt2
    public final void f1(m81 m81Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, m81Var);
        n1(parcelI1, 7);
    }

    @Override // defpackage.rt2
    public final void x0() {
        Parcel parcelI1 = i1();
        ClassLoader classLoader = sq2.a;
        parcelI1.writeStrongBinder(null);
        n1(parcelI1, 8);
    }
}
