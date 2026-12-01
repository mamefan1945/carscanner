package defpackage;

import android.os.Binder;
import android.os.Bundle;
import android.os.Handler;
import android.os.IBinder;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ul1 extends Binder implements sj0 {
    public static final /* synthetic */ int b = 0;
    public final /* synthetic */ vl1 a;

    public ul1(vl1 vl1Var) {
        this.a = vl1Var;
        attachInterface(this, sj0.DESCRIPTOR);
    }

    @Override // defpackage.sj0
    public final void e1(int i, Bundle bundle) {
        vl1 vl1Var = this.a;
        Handler handler = vl1Var.b;
        if (handler != null) {
            handler.post(new z9(vl1Var, i, bundle, (byte) 3));
        } else {
            vl1Var.a(i, bundle);
        }
    }

    @Override // android.os.Binder
    public final boolean onTransact(int i, Parcel parcel, Parcel parcel2, int i2) {
        String str = sj0.DESCRIPTOR;
        if (i >= 1 && i <= 16777215) {
            parcel.enforceInterface(str);
        }
        if (i == 1598968902) {
            parcel2.writeString(str);
            return true;
        }
        if (i == 16777215) {
            parcel2.writeNoException();
            parcel2.writeInt(1);
            return true;
        }
        if (i != 1) {
            return super.onTransact(i, parcel, parcel2, i2);
        }
        e1(parcel.readInt(), (Bundle) parcel.readTypedObject(Bundle.CREATOR));
        return true;
    }

    @Override // android.os.IInterface
    public final IBinder asBinder() {
        return this;
    }
}
