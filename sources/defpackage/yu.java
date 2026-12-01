package defpackage;

import android.net.Uri;
import android.os.Binder;
import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import android.support.customtabs.IAuthTabCallback;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yu extends Binder implements oj0 {
    public static final /* synthetic */ int a = 0;

    @Override // defpackage.oj0
    public final boolean H(su suVar, Bundle bundle) {
        return false;
    }

    @Override // defpackage.oj0
    public final Bundle L(String str, Bundle bundle) {
        return null;
    }

    @Override // defpackage.oj0
    public final boolean M(lj0 lj0Var, Bundle bundle) {
        return false;
    }

    @Override // defpackage.oj0
    public final boolean M0(int i, lj0 lj0Var, Uri uri, Bundle bundle) {
        return false;
    }

    @Override // defpackage.oj0
    public final boolean N0(su suVar) {
        return false;
    }

    @Override // defpackage.oj0
    public final boolean O(mu muVar, Bundle bundle) {
        return false;
    }

    @Override // defpackage.oj0
    public final boolean Q0(lj0 lj0Var, pj0 pj0Var, Bundle bundle) {
        return false;
    }

    @Override // defpackage.oj0
    public final boolean T(long j) {
        return false;
    }

    @Override // defpackage.oj0
    public final boolean d0(lj0 lj0Var, Uri uri) {
        return false;
    }

    @Override // defpackage.oj0
    public final boolean o(lj0 lj0Var, Uri uri, Bundle bundle, List list) {
        return false;
    }

    @Override // android.os.Binder
    public final boolean onTransact(int i, Parcel parcel, Parcel parcel2, int i2) {
        IInterface iInterfaceQueryLocalInterface;
        String str = oj0.DESCRIPTOR;
        if (i >= 1 && i <= 16777215) {
            parcel.enforceInterface(str);
        }
        if (i == 1598968902) {
            parcel2.writeString(str);
            return true;
        }
        switch (i) {
            case 2:
                parcel.readLong();
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 3:
                lj0.g1(parcel.readStrongBinder());
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 4:
                lj0.g1(parcel.readStrongBinder());
                Parcelable.Creator creator = Bundle.CREATOR;
                parcel.createTypedArrayList(creator);
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 5:
                parcel.readString();
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 6:
                lj0.g1(parcel.readStrongBinder());
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 7:
                lj0.g1(parcel.readStrongBinder());
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 8:
                lj0.g1(parcel.readStrongBinder());
                parcel.readString();
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 9:
                lj0.g1(parcel.readStrongBinder());
                parcel.readInt();
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 10:
                lj0.g1(parcel.readStrongBinder());
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 11:
                lj0.g1(parcel.readStrongBinder());
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 12:
                lj0.g1(parcel.readStrongBinder());
                parcel.readInt();
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 13:
                lj0.g1(parcel.readStrongBinder());
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 14:
                lj0.g1(parcel.readStrongBinder());
                parcel.readStrongBinder();
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 15:
                lj0.g1(parcel.readStrongBinder());
                parcel2.writeNoException();
                return true;
            case 16:
                lj0.g1(parcel.readStrongBinder());
                parcel.createTypedArrayList(Uri.CREATOR);
                parcel2.writeNoException();
                return true;
            case 17:
            default:
                return super.onTransact(i, parcel, parcel2, i2);
            case 18:
                IBinder strongBinder = parcel.readStrongBinder();
                if (strongBinder != null && (iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface(IAuthTabCallback.DESCRIPTOR)) != null) {
                    boolean z = iInterfaceQueryLocalInterface instanceof IAuthTabCallback;
                }
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
        }
    }

    @Override // defpackage.oj0
    public final boolean p(int i, lj0 lj0Var, Uri uri, Bundle bundle) {
        return false;
    }

    @Override // defpackage.oj0
    public final boolean r0(lj0 lj0Var, Bundle bundle) {
        return false;
    }

    @Override // defpackage.oj0
    public final boolean y0(lj0 lj0Var, Uri uri, Bundle bundle) {
        return false;
    }

    @Override // defpackage.oj0
    public final int z0(lj0 lj0Var, String str, Bundle bundle) {
        return 0;
    }

    @Override // android.os.IInterface
    public final IBinder asBinder() {
        return this;
    }

    @Override // defpackage.oj0
    public final void U(lj0 lj0Var, List list, Bundle bundle) {
    }

    @Override // defpackage.oj0
    public final void q(lj0 lj0Var, Uri uri, Bundle bundle) {
    }
}
