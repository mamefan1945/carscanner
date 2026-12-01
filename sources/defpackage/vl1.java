package defpackage;

import android.os.Bundle;
import android.os.Handler;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.Parcelable;
import android.os.RemoteException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class vl1 implements Parcelable {
    public static final Parcelable.Creator<vl1> CREATOR = new tl3((byte) 13);
    public final boolean a;
    public final Handler b;
    public sj0 c;

    public vl1(Parcel parcel) {
        this.a = false;
        sj0 sj0Var = null;
        this.b = null;
        IBinder strongBinder = parcel.readStrongBinder();
        int i = ul1.b;
        if (strongBinder != null) {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface(sj0.DESCRIPTOR);
            if (iInterfaceQueryLocalInterface == null || !(iInterfaceQueryLocalInterface instanceof sj0)) {
                rj0 rj0Var = new rj0();
                rj0Var.a = strongBinder;
                sj0Var = rj0Var;
            } else {
                sj0Var = (sj0) iInterfaceQueryLocalInterface;
            }
        }
        this.c = sj0Var;
    }

    public final void b(int i, Bundle bundle) {
        if (this.a) {
            Handler handler = this.b;
            if (handler != null) {
                handler.post(new z9(this, i, bundle, (byte) 3));
                return;
            } else {
                a(i, bundle);
                return;
            }
        }
        sj0 sj0Var = this.c;
        if (sj0Var != null) {
            try {
                sj0Var.e1(i, bundle);
            } catch (RemoteException unused) {
            }
        }
    }

    @Override // android.os.Parcelable
    public final int describeContents() {
        return 0;
    }

    @Override // android.os.Parcelable
    public final void writeToParcel(Parcel parcel, int i) {
        synchronized (this) {
            try {
                sj0 ul1Var = this.c;
                if (ul1Var == null) {
                    ul1Var = new ul1(this);
                    this.c = ul1Var;
                }
                parcel.writeStrongBinder(ul1Var.asBinder());
            } catch (Throwable th) {
                throw th;
            }
        }
    }

    public vl1(Handler handler) {
        this.a = true;
        this.b = handler;
    }

    public void a(int i, Bundle bundle) {
    }
}
