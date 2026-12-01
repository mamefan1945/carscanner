package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class gz2 extends bj2 implements iz2 {
    public final fz2 s1(m81 m81Var, nv2 nv2Var) {
        fz2 dz2Var;
        Parcel parcelI1 = i1();
        sq2.e(parcelI1, m81Var);
        sq2.e(parcelI1, nv2Var);
        parcelI1.writeInt(250505300);
        Parcel parcelM1 = m1(parcelI1, 2);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            dz2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.signals.ISignalGenerator");
            dz2Var = iInterfaceQueryLocalInterface instanceof fz2 ? (fz2) iInterfaceQueryLocalInterface : new dz2(strongBinder);
        }
        parcelM1.recycle();
        return dz2Var;
    }
}
