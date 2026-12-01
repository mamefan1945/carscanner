package defpackage;

import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.dynamic.IObjectWrapper;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ua3 extends rq2 implements yy2 {
    public tu2 a;

    public ua3() {
        super("com.google.android.gms.ads.internal.client.IAdManager");
    }

    @Override // defpackage.yy2
    public final void D(ac3 ac3Var) {
        this.a = ac3Var;
    }

    @Override // defpackage.yy2
    public final String F() {
        return null;
    }

    @Override // defpackage.yy2
    public final IObjectWrapper J() {
        return null;
    }

    @Override // defpackage.yy2
    public final x13 J0() {
        return null;
    }

    @Override // defpackage.yy2
    public final boolean P0() {
        return false;
    }

    @Override // defpackage.yy2
    public final boolean W0() {
        return false;
    }

    @Override // defpackage.yy2
    public final tu2 c() {
        return null;
    }

    @Override // defpackage.yy2
    public final hk3 e() {
        return null;
    }

    @Override // defpackage.yy2
    public final y63 f() {
        return null;
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        tu2 lu2Var = null;
        switch (i) {
            case 1:
                parcel2.writeNoException();
                ClassLoader classLoader = sq2.a;
                parcel2.writeStrongBinder(null);
                return true;
            case 2:
                parcel2.writeNoException();
                return true;
            case 3:
                parcel2.writeNoException();
                ClassLoader classLoader2 = sq2.a;
                parcel2.writeInt(0);
                return true;
            case 4:
                oh3 oh3Var = (oh3) sq2.a(parcel, oh3.CREATOR);
                sq2.b(parcel);
                k(oh3Var);
                parcel2.writeNoException();
                parcel2.writeInt(0);
                return true;
            case 5:
                parcel2.writeNoException();
                return true;
            case 6:
                parcel2.writeNoException();
                return true;
            case 7:
                IBinder strongBinder = parcel.readStrongBinder();
                if (strongBinder != null) {
                    IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdListener");
                    lu2Var = iInterfaceQueryLocalInterface instanceof tu2 ? (tu2) iInterfaceQueryLocalInterface : new lu2(strongBinder);
                }
                sq2.b(parcel);
                this.a = lu2Var;
                parcel2.writeNoException();
                return true;
            case 8:
                IBinder strongBinder2 = parcel.readStrongBinder();
                if (strongBinder2 != null) {
                    strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.client.IAppEventListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 9:
                parcel2.writeNoException();
                return true;
            case 10:
                parcel2.writeNoException();
                return true;
            case 11:
                parcel2.writeNoException();
                return true;
            case 12:
                parcel2.writeNoException();
                ClassLoader classLoader3 = sq2.a;
                parcel2.writeInt(0);
                return true;
            case 13:
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 14:
                IBinder strongBinder3 = parcel.readStrongBinder();
                if (strongBinder3 != null) {
                    strongBinder3.queryLocalInterface("com.google.android.gms.ads.internal.purchase.client.IInAppPurchaseListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 15:
                IBinder strongBinder4 = parcel.readStrongBinder();
                if (strongBinder4 != null) {
                    strongBinder4.queryLocalInterface("com.google.android.gms.ads.internal.purchase.client.IPlayStorePurchaseListener");
                }
                parcel.readString();
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 16:
            case 17:
            case 27:
            case 28:
            default:
                return false;
            case 18:
                parcel2.writeNoException();
                parcel2.writeString(null);
                return true;
            case 19:
                IBinder strongBinder5 = parcel.readStrongBinder();
                if (strongBinder5 != null) {
                    strongBinder5.queryLocalInterface("com.google.android.gms.ads.internal.customrenderedad.client.IOnCustomRenderedAdLoadedListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 20:
                IBinder strongBinder6 = parcel.readStrongBinder();
                if (strongBinder6 != null) {
                    strongBinder6.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdClickListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 21:
                IBinder strongBinder7 = parcel.readStrongBinder();
                if (strongBinder7 != null) {
                    strongBinder7.queryLocalInterface("com.google.android.gms.ads.internal.client.ICorrelationIdProvider");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 22:
                sq2.f(parcel);
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 23:
                parcel2.writeNoException();
                ClassLoader classLoader4 = sq2.a;
                parcel2.writeInt(0);
                return true;
            case 24:
                IBinder strongBinder8 = parcel.readStrongBinder();
                if (strongBinder8 != null) {
                    strongBinder8.queryLocalInterface("com.google.android.gms.ads.internal.reward.client.IRewardedVideoAdListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 25:
                parcel.readString();
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 26:
                parcel2.writeNoException();
                ClassLoader classLoader5 = sq2.a;
                parcel2.writeStrongBinder(null);
                return true;
            case 29:
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 30:
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 31:
                parcel2.writeNoException();
                parcel2.writeString(null);
                return true;
            case 32:
                parcel2.writeNoException();
                ClassLoader classLoader6 = sq2.a;
                parcel2.writeStrongBinder(null);
                return true;
            case 33:
                parcel2.writeNoException();
                ClassLoader classLoader7 = sq2.a;
                parcel2.writeStrongBinder(null);
                return true;
            case 34:
                sq2.f(parcel);
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 35:
                parcel2.writeNoException();
                parcel2.writeString(null);
                return true;
            case 36:
                IBinder strongBinder9 = parcel.readStrongBinder();
                if (strongBinder9 != null) {
                    strongBinder9.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdMetadataListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 37:
                Bundle bundle = new Bundle();
                parcel2.writeNoException();
                sq2.d(parcel2, bundle);
                return true;
            case 38:
                parcel.readString();
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 39:
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 40:
                IBinder strongBinder10 = parcel.readStrongBinder();
                if (strongBinder10 != null) {
                    strongBinder10.queryLocalInterface("com.google.android.gms.ads.internal.appopen.client.IAppOpenAdLoadCallback");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 41:
                parcel2.writeNoException();
                ClassLoader classLoader8 = sq2.a;
                parcel2.writeStrongBinder(null);
                return true;
            case 42:
                IBinder strongBinder11 = parcel.readStrongBinder();
                if (strongBinder11 != null) {
                    strongBinder11.queryLocalInterface("com.google.android.gms.ads.internal.client.IOnPaidEventListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 43:
                IBinder strongBinder12 = parcel.readStrongBinder();
                if (strongBinder12 != null) {
                    strongBinder12.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdLoadCallback");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 44:
                m81.k1(parcel.readStrongBinder());
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 45:
                IBinder strongBinder13 = parcel.readStrongBinder();
                if (strongBinder13 != null) {
                    strongBinder13.queryLocalInterface("com.google.android.gms.ads.internal.client.IFullScreenContentCallback");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 46:
                parcel2.writeNoException();
                ClassLoader classLoader9 = sq2.a;
                parcel2.writeInt(0);
                return true;
        }
    }

    @Override // defpackage.yy2
    public final r73 h() {
        return null;
    }

    @Override // defpackage.yy2
    public final boolean k(oh3 oh3Var) {
        li3.c("This app is using a lightweight version of the Google Mobile Ads SDK that requires the latest Google Play services to be installed, but Google Play services is either missing or out of date.");
        ea3.zza.post(new h2(this, (byte) 26));
        return false;
    }

    @Override // defpackage.yy2
    public final void W() {
    }

    @Override // defpackage.yy2
    public final void c1() {
    }

    @Override // defpackage.yy2
    public final void q0() {
    }

    @Override // defpackage.yy2
    public final void z() {
    }

    @Override // defpackage.yy2
    public final void B(tb3 tb3Var) {
    }

    @Override // defpackage.yy2
    public final void C0(hk3 hk3Var) {
    }

    @Override // defpackage.yy2
    public final void D0(er2 er2Var) {
    }

    @Override // defpackage.yy2
    public final void G0(boolean z) {
    }

    @Override // defpackage.yy2
    public final void I0(wq2 wq2Var) {
    }

    @Override // defpackage.yy2
    public final void Q(m81 m81Var) {
    }

    @Override // defpackage.yy2
    public final void S(tr2 tr2Var) {
    }

    @Override // defpackage.yy2
    public final void Y0(tr2 tr2Var) {
    }

    @Override // defpackage.yy2
    public final void b1(boolean z) {
    }

    @Override // defpackage.yy2
    public final void i0(tq2 tq2Var) {
    }

    @Override // defpackage.yy2
    public final void I(oh3 oh3Var, bd3 bd3Var) {
    }
}
