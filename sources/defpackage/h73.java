package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.maps.GoogleMapOptions;
import com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class h73 extends bj2 {
    public final ICameraUpdateFactoryDelegate s1() {
        ICameraUpdateFactoryDelegate qr2Var;
        Parcel parcelH1 = h1(i1(), 4);
        IBinder strongBinder = parcelH1.readStrongBinder();
        if (strongBinder == null) {
            qr2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate");
            qr2Var = iInterfaceQueryLocalInterface instanceof ICameraUpdateFactoryDelegate ? (ICameraUpdateFactoryDelegate) iInterfaceQueryLocalInterface : new qr2(strongBinder, "com.google.android.gms.maps.internal.ICameraUpdateFactoryDelegate", (byte) 3);
        }
        parcelH1.recycle();
        return qr2Var;
    }

    public final ug3 t1(m81 m81Var, GoogleMapOptions googleMapOptions) {
        ug3 ug3Var;
        Parcel parcelI1 = i1();
        qz2.d(parcelI1, m81Var);
        qz2.c(parcelI1, googleMapOptions);
        Parcel parcelH1 = h1(parcelI1, 3);
        IBinder strongBinder = parcelH1.readStrongBinder();
        if (strongBinder == null) {
            ug3Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.internal.IMapViewDelegate");
            ug3Var = iInterfaceQueryLocalInterface instanceof ug3 ? (ug3) iInterfaceQueryLocalInterface : new ug3(strongBinder, "com.google.android.gms.maps.internal.IMapViewDelegate", (byte) 3);
        }
        parcelH1.recycle();
        return ug3Var;
    }

    public final bg3 u1() {
        bg3 de3Var;
        Parcel parcelH1 = h1(i1(), 5);
        IBinder strongBinder = parcelH1.readStrongBinder();
        int i = gf3.b;
        if (strongBinder == null) {
            de3Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.maps.model.internal.IBitmapDescriptorFactoryDelegate");
            de3Var = iInterfaceQueryLocalInterface instanceof bg3 ? (bg3) iInterfaceQueryLocalInterface : new de3(strongBinder, "com.google.android.gms.maps.model.internal.IBitmapDescriptorFactoryDelegate", (byte) 3);
        }
        parcelH1.recycle();
        return de3Var;
    }
}
