package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.dynamic.IObjectWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ey2 extends bj2 implements yy2 {
    public ey2(IBinder iBinder) {
        super(iBinder, "com.google.android.gms.ads.internal.client.IAdManager", (byte) 5);
    }

    @Override // defpackage.yy2
    public final void B(tb3 tb3Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, tb3Var);
        n1(parcelI1, 29);
    }

    @Override // defpackage.yy2
    public final void C0(hk3 hk3Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, hk3Var);
        n1(parcelI1, 13);
    }

    @Override // defpackage.yy2
    public final void D(ac3 ac3Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, ac3Var);
        n1(parcelI1, 7);
    }

    @Override // defpackage.yy2
    public final void D0(er2 er2Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, er2Var);
        n1(parcelI1, 45);
    }

    @Override // defpackage.yy2
    public final String F() {
        Parcel parcelM1 = m1(i1(), 31);
        String string = parcelM1.readString();
        parcelM1.recycle();
        return string;
    }

    @Override // defpackage.yy2
    public final void G0(boolean z) {
        Parcel parcelI1 = i1();
        ClassLoader classLoader = sq2.a;
        parcelI1.writeInt(z ? 1 : 0);
        n1(parcelI1, 34);
    }

    @Override // defpackage.yy2
    public final void I(oh3 oh3Var, bd3 bd3Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, oh3Var);
        sq2.e(parcelI1, bd3Var);
        n1(parcelI1, 43);
    }

    @Override // defpackage.yy2
    public final void I0(wq2 wq2Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, wq2Var);
        n1(parcelI1, 40);
    }

    @Override // defpackage.yy2
    public final IObjectWrapper J() {
        return kr2.c(m1(i1(), 1));
    }

    @Override // defpackage.yy2
    public final x13 J0() {
        x13 n13Var;
        Parcel parcelM1 = m1(i1(), 32);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            n13Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAppEventListener");
            n13Var = iInterfaceQueryLocalInterface instanceof x13 ? (x13) iInterfaceQueryLocalInterface : new n13(strongBinder);
        }
        parcelM1.recycle();
        return n13Var;
    }

    @Override // defpackage.yy2
    public final boolean P0() {
        Parcel parcelM1 = m1(i1(), 46);
        ClassLoader classLoader = sq2.a;
        boolean z = parcelM1.readInt() != 0;
        parcelM1.recycle();
        return z;
    }

    @Override // defpackage.yy2
    public final void Q(m81 m81Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, m81Var);
        n1(parcelI1, 44);
    }

    @Override // defpackage.yy2
    public final void S(tr2 tr2Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, tr2Var);
        n1(parcelI1, 42);
    }

    @Override // defpackage.yy2
    public final void W() {
        n1(i1(), 2);
    }

    @Override // defpackage.yy2
    public final boolean W0() {
        Parcel parcelM1 = m1(i1(), 23);
        ClassLoader classLoader = sq2.a;
        boolean z = parcelM1.readInt() != 0;
        parcelM1.recycle();
        return z;
    }

    @Override // defpackage.yy2
    public final void Y0(tr2 tr2Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, tr2Var);
        n1(parcelI1, 20);
    }

    @Override // defpackage.yy2
    public final void b1(boolean z) {
        Parcel parcelI1 = i1();
        ClassLoader classLoader = sq2.a;
        parcelI1.writeInt(z ? 1 : 0);
        n1(parcelI1, 22);
    }

    @Override // defpackage.yy2
    public final tu2 c() {
        tu2 lu2Var;
        Parcel parcelM1 = m1(i1(), 33);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            lu2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdListener");
            lu2Var = iInterfaceQueryLocalInterface instanceof tu2 ? (tu2) iInterfaceQueryLocalInterface : new lu2(strongBinder);
        }
        parcelM1.recycle();
        return lu2Var;
    }

    @Override // defpackage.yy2
    public final void c1() {
        n1(i1(), 11);
    }

    @Override // defpackage.yy2
    public final hk3 e() {
        Parcel parcelM1 = m1(i1(), 12);
        hk3 hk3Var = (hk3) sq2.a(parcelM1, hk3.CREATOR);
        parcelM1.recycle();
        return hk3Var;
    }

    @Override // defpackage.yy2
    public final y63 f() {
        y63 p63Var;
        Parcel parcelM1 = m1(i1(), 41);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            p63Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IResponseInfo");
            p63Var = iInterfaceQueryLocalInterface instanceof y63 ? (y63) iInterfaceQueryLocalInterface : new p63(strongBinder);
        }
        parcelM1.recycle();
        return p63Var;
    }

    @Override // defpackage.yy2
    public final r73 h() {
        r73 d73Var;
        Parcel parcelM1 = m1(i1(), 26);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            d73Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IVideoController");
            d73Var = iInterfaceQueryLocalInterface instanceof r73 ? (r73) iInterfaceQueryLocalInterface : new d73(strongBinder);
        }
        parcelM1.recycle();
        return d73Var;
    }

    @Override // defpackage.yy2
    public final void i0(tq2 tq2Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, tq2Var);
        n1(parcelI1, 8);
    }

    @Override // defpackage.yy2
    public final boolean k(oh3 oh3Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, oh3Var);
        Parcel parcelM1 = m1(parcelI1, 4);
        boolean z = parcelM1.readInt() != 0;
        parcelM1.recycle();
        return z;
    }

    @Override // defpackage.yy2
    public final void q0() {
        n1(i1(), 6);
    }

    @Override // defpackage.yy2
    public final void z() {
        n1(i1(), 5);
    }
}
