package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class e33 extends rq2 implements h33 {
    public static h33 asInterface(IBinder iBinder) {
        if (iBinder == null) {
            return null;
        }
        IInterface iInterfaceQueryLocalInterface = iBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.ILiteSdkInfo");
        return iInterfaceQueryLocalInterface instanceof h33 ? (h33) iInterfaceQueryLocalInterface : new b33(iBinder, "com.google.android.gms.ads.internal.client.ILiteSdkInfo", (byte) 5);
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        if (i == 1) {
            da3 liteSdkVersion = getLiteSdkVersion();
            parcel2.writeNoException();
            sq2.d(parcel2, liteSdkVersion);
            return true;
        }
        if (i != 2) {
            return false;
        }
        rv2 adapterCreator = getAdapterCreator();
        parcel2.writeNoException();
        sq2.e(parcel2, adapterCreator);
        return true;
    }
}
