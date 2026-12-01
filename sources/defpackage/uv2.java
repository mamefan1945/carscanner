package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class uv2 extends rq2 implements r73 {
    public static final /* synthetic */ int c = 0;
    public final Object a;
    public volatile z73 b;

    public uv2() {
        super("com.google.android.gms.ads.internal.client.IVideoController");
        this.a = new Object();
    }

    @Override // defpackage.r73
    public final void N() throws RemoteException {
        throw new RemoteException();
    }

    @Override // defpackage.r73
    public final boolean R() throws RemoteException {
        throw new RemoteException();
    }

    @Override // defpackage.r73
    public final void f() throws RemoteException {
        throw new RemoteException();
    }

    @Override // defpackage.r73
    public final void g(boolean z) throws RemoteException {
        throw new RemoteException();
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) throws RemoteException {
        z73 z73Var;
        z73 v73Var = null;
        switch (i) {
            case 1:
                h();
                throw null;
            case 2:
                f();
                throw null;
            case 3:
                boolean zF = sq2.f(parcel);
                sq2.b(parcel);
                g(zF);
                throw null;
            case 4:
                ui2.h();
                return false;
            case 5:
                ui2.h();
                return false;
            case 6:
                ui2.h();
                return false;
            case 7:
                ui2.h();
                return false;
            case 8:
                IBinder strongBinder = parcel.readStrongBinder();
                if (strongBinder != null) {
                    IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IVideoLifecycleCallbacks");
                    v73Var = iInterfaceQueryLocalInterface instanceof z73 ? (z73) iInterfaceQueryLocalInterface : new v73(strongBinder, "com.google.android.gms.ads.internal.client.IVideoLifecycleCallbacks", (byte) 5);
                }
                sq2.b(parcel);
                s(v73Var);
                parcel2.writeNoException();
                return true;
            case 9:
                ui2.h();
                return false;
            case 10:
                ui2.h();
                return false;
            case 11:
                synchronized (this.a) {
                    z73Var = this.b;
                    break;
                }
                parcel2.writeNoException();
                sq2.e(parcel2, z73Var);
                return true;
            case 12:
                ui2.h();
                return false;
            case 13:
                N();
                throw null;
            default:
                return false;
        }
    }

    @Override // defpackage.r73
    public final void h() throws RemoteException {
        throw new RemoteException();
    }

    @Override // defpackage.r73
    public final boolean l() throws RemoteException {
        throw new RemoteException();
    }

    @Override // defpackage.r73
    public final int r() throws RemoteException {
        throw new RemoteException();
    }

    @Override // defpackage.r73
    public final void s(z73 z73Var) {
        synchronized (this.a) {
            this.b = z73Var;
        }
    }

    @Override // defpackage.r73
    public final boolean x() throws RemoteException {
        throw new RemoteException();
    }
}
