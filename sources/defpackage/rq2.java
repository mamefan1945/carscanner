package defpackage;

import android.os.Binder;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class rq2 extends Binder implements IInterface {
    public rq2(String str) {
        attachInterface(this, str);
    }

    public boolean g1(int i, Parcel parcel, Parcel parcel2) {
        if (i == 1) {
            ((rb3) this).a.onVideoStart();
        } else if (i == 2) {
            ((rb3) this).a.onVideoPlay();
        } else if (i == 3) {
            ((rb3) this).a.onVideoPause();
        } else if (i == 4) {
            ((rb3) this).a.onVideoEnd();
        } else {
            if (i != 5) {
                return false;
            }
            boolean zF = sq2.f(parcel);
            sq2.b(parcel);
            ((rb3) this).a.onVideoMute(zF);
        }
        parcel2.writeNoException();
        return true;
    }

    @Override // android.os.Binder
    public boolean onTransact(int i, Parcel parcel, Parcel parcel2, int i2) {
        if (i <= 16777215) {
            parcel.enforceInterface(getInterfaceDescriptor());
        } else if (super.onTransact(i, parcel, parcel2, i2)) {
            return true;
        }
        return g1(i, parcel, parcel2);
    }

    @Override // android.os.IInterface
    public IBinder asBinder() {
        return this;
    }
}
