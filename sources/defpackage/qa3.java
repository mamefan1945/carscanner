package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.ads.formats.AdManagerAdViewOptions;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qa3 extends rq2 implements ux2 {
    public tu2 a;

    public qa3() {
        super("com.google.android.gms.ads.internal.client.IAdLoaderBuilder");
    }

    @Override // defpackage.ux2
    public final jw2 a() {
        return new na3(this);
    }

    @Override // defpackage.ux2
    public final void g0(ac3 ac3Var) {
        this.a = ac3Var;
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        tu2 lu2Var;
        switch (i) {
            case 1:
                na3 na3Var = new na3(this);
                parcel2.writeNoException();
                sq2.e(parcel2, na3Var);
                return true;
            case 2:
                IBinder strongBinder = parcel.readStrongBinder();
                if (strongBinder == null) {
                    lu2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdListener");
                    lu2Var = iInterfaceQueryLocalInterface instanceof tu2 ? (tu2) iInterfaceQueryLocalInterface : new lu2(strongBinder);
                }
                sq2.b(parcel);
                this.a = lu2Var;
                parcel2.writeNoException();
                return true;
            case 3:
                IBinder strongBinder2 = parcel.readStrongBinder();
                if (strongBinder2 != null) {
                    strongBinder2.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.IOnAppInstallAdLoadedListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 4:
                IBinder strongBinder3 = parcel.readStrongBinder();
                if (strongBinder3 != null) {
                    strongBinder3.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.IOnContentAdLoadedListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 5:
                parcel.readString();
                IBinder strongBinder4 = parcel.readStrongBinder();
                if (strongBinder4 != null) {
                    strongBinder4.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.IOnCustomTemplateAdLoadedListener");
                }
                IBinder strongBinder5 = parcel.readStrongBinder();
                if (strongBinder5 != null) {
                    strongBinder5.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.IOnCustomClickListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 6:
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 7:
                IBinder strongBinder6 = parcel.readStrongBinder();
                if (strongBinder6 != null) {
                    strongBinder6.queryLocalInterface("com.google.android.gms.ads.internal.client.ICorrelationIdProvider");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 8:
                IBinder strongBinder7 = parcel.readStrongBinder();
                if (strongBinder7 != null) {
                    strongBinder7.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.IOnPublisherAdViewLoadedListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 9:
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 10:
                IBinder strongBinder8 = parcel.readStrongBinder();
                if (strongBinder8 != null) {
                    strongBinder8.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.IOnUnifiedNativeAdLoadedListener");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 11:
            case 12:
            default:
                return false;
            case 13:
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 14:
                IBinder strongBinder9 = parcel.readStrongBinder();
                if (strongBinder9 != null) {
                    strongBinder9.queryLocalInterface("com.google.android.gms.ads.internal.instream.client.IInstreamAdLoadCallback");
                }
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
            case 15:
                sq2.b(parcel);
                parcel2.writeNoException();
                return true;
        }
    }

    @Override // defpackage.ux2
    public final void a1(AdManagerAdViewOptions adManagerAdViewOptions) {
    }

    @Override // defpackage.ux2
    public final void n(au2 au2Var) {
    }

    @Override // defpackage.ux2
    public final void u0(ht2 ht2Var) {
    }

    @Override // defpackage.ux2
    public final void O0(tr2 tr2Var, hk3 hk3Var) {
    }

    @Override // defpackage.ux2
    public final void P(String str, eu2 eu2Var, eu2 eu2Var2) {
    }
}
