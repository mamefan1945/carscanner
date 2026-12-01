package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class hb3 extends rq2 implements ly2 {
    public static final /* synthetic */ int a = 0;

    public static void h1(final oy2 oy2Var) {
        li3.c("This app is using a lightweight version of the Google Mobile Ads SDK that requires the latest Google Play services to be installed, but Google Play services is either missing or out of date.");
        ea3.zza.post(new Runnable() { // from class: fb3
            @Override // java.lang.Runnable
            public final void run() {
                oy2 oy2Var2 = oy2Var;
                if (oy2Var2 != null) {
                    try {
                        oy2Var2.j();
                    } catch (RemoteException e) {
                        li3.g("#007 Could not call remote method.", e);
                    }
                }
            }
        });
    }

    @Override // defpackage.ly2
    public final void L0(oh3 oh3Var, qy2 qy2Var) {
        h1(qy2Var);
    }

    @Override // defpackage.ly2
    public final y63 b() {
        return null;
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        oy2 ny2Var = null;
        switch (i) {
            case 1:
                IBinder strongBinder = parcel.readStrongBinder();
                if (strongBinder != null) {
                    IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardedAdLoadCallback");
                    ny2Var = iInterfaceQueryLocalInterface instanceof oy2 ? (oy2) iInterfaceQueryLocalInterface : new ny2(strongBinder);
                }
                sq2.b(parcel);
                h1(ny2Var);
                parcel2.writeNoException();
                return true;
            case 2:
                IBinder strongBinder2 = parcel.readStrongBinder();
                if (strongBinder2 != null) {
                    strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardedAdCallback");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 3:
                parcel2.writeNoException();
                ClassLoader classLoader = sq2.a;
                parcel2.writeInt(0);
                return true;
            case 4:
                parcel2.writeNoException();
                parcel2.writeString("");
                return true;
            case 5:
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 6:
                IBinder strongBinder3 = parcel.readStrongBinder();
                if (strongBinder3 != null) {
                    strongBinder3.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardedAdSkuListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 7:
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 8:
                IBinder strongBinder4 = parcel.readStrongBinder();
                if (strongBinder4 != null) {
                    strongBinder4.queryLocalInterface("com.google.android.gms.ads.internal.client.IOnAdMetadataChangedListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 9:
                Bundle bundle = new Bundle();
                parcel2.writeNoException();
                sq2.d(parcel2, bundle);
                return true;
            case 10:
                m81.k1(parcel.readStrongBinder());
                ClassLoader classLoader2 = sq2.a;
                parcel.readInt();
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 11:
                parcel2.writeNoException();
                ClassLoader classLoader3 = sq2.a;
                parcel2.writeStrongBinder(null);
                return true;
            case 12:
                parcel2.writeNoException();
                ClassLoader classLoader4 = sq2.a;
                parcel2.writeStrongBinder(null);
                return true;
            case 13:
                IBinder strongBinder5 = parcel.readStrongBinder();
                if (strongBinder5 != null) {
                    strongBinder5.queryLocalInterface("com.google.android.gms.ads.internal.client.IOnPaidEventListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 14:
                IBinder strongBinder6 = parcel.readStrongBinder();
                if (strongBinder6 != null) {
                    IInterface iInterfaceQueryLocalInterface2 = strongBinder6.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardedAdLoadCallback");
                    ny2Var = iInterfaceQueryLocalInterface2 instanceof oy2 ? (oy2) iInterfaceQueryLocalInterface2 : new ny2(strongBinder6);
                }
                sq2.b(parcel);
                h1(ny2Var);
                parcel2.writeNoException();
                return true;
            case 15:
                sq2.f(parcel);
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            default:
                return false;
        }
    }

    @Override // defpackage.ly2
    public final jy2 i() {
        return null;
    }

    @Override // defpackage.ly2
    public final void v0(oh3 oh3Var, qy2 qy2Var) {
        h1(qy2Var);
    }

    @Override // defpackage.ly2
    public final Bundle zzb() {
        return new Bundle();
    }

    @Override // defpackage.ly2
    public final void C(wy2 wy2Var) {
    }

    @Override // defpackage.ly2
    public final void a0(tr2 tr2Var) {
    }

    @Override // defpackage.ly2
    public final void k0(m81 m81Var) {
    }

    @Override // defpackage.ly2
    public final void m0(boolean z) {
    }

    @Override // defpackage.ly2
    public final void t(tr2 tr2Var) {
    }

    @Override // defpackage.ly2
    public final void v(ry2 ry2Var) {
    }
}
