package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bu2 extends bj2 {
    public final r73 s1() {
        r73 d73Var;
        Parcel parcelM1 = m1(i1(), 11);
        IBinder strongBinder = parcelM1.readStrongBinder();
        int i = uv2.c;
        if (strongBinder == null) {
            d73Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IVideoController");
            d73Var = iInterfaceQueryLocalInterface instanceof r73 ? (r73) iInterfaceQueryLocalInterface : new d73(strongBinder);
        }
        parcelM1.recycle();
        return d73Var;
    }

    public final it2 t1() {
        it2 it2Var;
        Parcel parcelM1 = m1(i1(), 14);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            it2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.IAttributionInfo");
            it2Var = iInterfaceQueryLocalInterface instanceof it2 ? (it2) iInterfaceQueryLocalInterface : new it2(strongBinder, "com.google.android.gms.ads.internal.formats.client.IAttributionInfo", (byte) 5);
        }
        parcelM1.recycle();
        return it2Var;
    }

    public final kt2 u1() {
        kt2 jt2Var;
        Parcel parcelM1 = m1(i1(), 5);
        IBinder strongBinder = parcelM1.readStrongBinder();
        if (strongBinder == null) {
            jt2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.INativeAdImage");
            jt2Var = iInterfaceQueryLocalInterface instanceof kt2 ? (kt2) iInterfaceQueryLocalInterface : new jt2(strongBinder);
        }
        parcelM1.recycle();
        return jt2Var;
    }
}
