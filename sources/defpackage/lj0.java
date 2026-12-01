package defpackage;

import android.net.Uri;
import android.os.Binder;
import android.os.Bundle;
import android.os.IBinder;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class lj0 extends Binder implements mj0 {
    public lj0() {
        attachInterface(this, mj0.DESCRIPTOR);
    }

    public static void g1(IBinder iBinder) {
        if (iBinder == null) {
            return;
        }
        iBinder.queryLocalInterface(mj0.DESCRIPTOR);
    }

    @Override // android.os.Binder
    public final boolean onTransact(int i, Parcel parcel, Parcel parcel2, int i2) {
        String str = mj0.DESCRIPTOR;
        if (i >= 1 && i <= 16777215) {
            parcel.enforceInterface(str);
        }
        if (i == 1598968902) {
            parcel2.writeString(str);
            return true;
        }
        switch (i) {
            case 2:
                onNavigationEvent(parcel.readInt(), (Bundle) px2.q(parcel, Bundle.CREATOR));
                return true;
            case 3:
                t0(parcel.readString(), (Bundle) px2.q(parcel, Bundle.CREATOR));
                return true;
            case 4:
                V0((Bundle) px2.q(parcel, Bundle.CREATOR));
                parcel2.writeNoException();
                return true;
            case 5:
                S0(parcel.readString(), (Bundle) px2.q(parcel, Bundle.CREATOR));
                parcel2.writeNoException();
                return true;
            case 6:
                X0(parcel.readInt(), (Uri) px2.q(parcel, Uri.CREATOR), parcel.readInt() != 0, (Bundle) px2.q(parcel, Bundle.CREATOR));
                return true;
            case 7:
                Bundle bundleK = K(parcel.readString(), (Bundle) px2.q(parcel, Bundle.CREATOR));
                parcel2.writeNoException();
                if (bundleK == null) {
                    parcel2.writeInt(0);
                    return true;
                }
                parcel2.writeInt(1);
                bundleK.writeToParcel(parcel2, 1);
                return true;
            case 8:
                j0(parcel.readInt(), parcel.readInt(), (Bundle) px2.q(parcel, Bundle.CREATOR));
                return true;
            case 9:
                onWarmupCompleted((Bundle) px2.q(parcel, Bundle.CREATOR));
                return true;
            case 10:
                y(parcel.readInt(), parcel.readInt(), parcel.readInt(), parcel.readInt(), parcel.readInt(), (Bundle) px2.q(parcel, Bundle.CREATOR));
                return true;
            case 11:
                V((Bundle) px2.q(parcel, Bundle.CREATOR));
                return true;
            case 12:
                b0((Bundle) px2.q(parcel, Bundle.CREATOR));
                return true;
            default:
                return super.onTransact(i, parcel, parcel2, i2);
        }
    }

    @Override // android.os.IInterface
    public IBinder asBinder() {
        return this;
    }
}
