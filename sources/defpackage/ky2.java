package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ky2 extends bj2 implements ly2 {
    public ky2(IBinder iBinder) {
        super(iBinder, "com.google.android.gms.ads.internal.rewarded.client.IRewardedAd", (byte) 5);
    }

    @Override // defpackage.ly2
    public final void C(wy2 wy2Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, wy2Var);
        n1(parcelI1, 2);
    }

    @Override // defpackage.ly2
    public final void L0(oh3 oh3Var, qy2 qy2Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, oh3Var);
        sq2.e(parcelI1, qy2Var);
        n1(parcelI1, 14);
    }

    @Override // defpackage.ly2
    public final void a0(tr2 tr2Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, tr2Var);
        n1(parcelI1, 8);
    }

    @Override // defpackage.ly2
    public final y63 b() {
        Parcel parcelM1 = m1(i1(), 12);
        y63 y63VarH1 = u63.h1(parcelM1.readStrongBinder());
        parcelM1.recycle();
        return y63VarH1;
    }

    @Override // defpackage.ly2
    public final jy2 i() {
        jy2 jy2Var;
        Parcel parcelM1 = m1(i1(), 11);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            jy2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardItem");
            jy2Var = iInterfaceQueryLocalInterface instanceof jy2 ? (jy2) iInterfaceQueryLocalInterface : new jy2(strongBinder);
        }
        parcelM1.recycle();
        return jy2Var;
    }

    @Override // defpackage.ly2
    public final void k0(m81 m81Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, m81Var);
        n1(parcelI1, 5);
    }

    @Override // defpackage.ly2
    public final void m0(boolean z) {
        Parcel parcelI1 = i1();
        ClassLoader classLoader = sq2.a;
        parcelI1.writeInt(z ? 1 : 0);
        n1(parcelI1, 15);
    }

    @Override // defpackage.ly2
    public final void t(tr2 tr2Var) {
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, tr2Var);
        n1(parcelI1, 13);
    }

    @Override // defpackage.ly2
    public final void v(ry2 ry2Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, ry2Var);
        n1(parcelI1, 7);
    }

    @Override // defpackage.ly2
    public final void v0(oh3 oh3Var, qy2 qy2Var) {
        Parcel parcelI1 = i1();
        sq2.c(parcelI1, oh3Var);
        sq2.e(parcelI1, qy2Var);
        n1(parcelI1, 1);
    }

    @Override // defpackage.ly2
    public final Bundle zzb() {
        Parcel parcelM1 = m1(i1(), 9);
        Bundle bundle = (Bundle) sq2.a(parcelM1, Bundle.CREATOR);
        parcelM1.recycle();
        return bundle;
    }
}
