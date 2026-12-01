package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class au2 extends rq2 implements IInterface {
    public au2() {
        super("com.google.android.gms.ads.internal.formats.client.IOnUnifiedNativeAdLoadedListener");
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        bu2 bu2Var;
        if (i != 1) {
            return false;
        }
        IBinder strongBinder = parcel.readStrongBinder();
        if (strongBinder == null) {
            bu2Var = null;
        } else {
            IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.formats.client.IUnifiedNativeAd");
            bu2Var = iInterfaceQueryLocalInterface instanceof bu2 ? (bu2) iInterfaceQueryLocalInterface : new bu2(strongBinder, "com.google.android.gms.ads.internal.formats.client.IUnifiedNativeAd", (byte) 5);
        }
        sq2.b(parcel);
        h1(bu2Var);
        parcel2.writeNoException();
        return true;
    }

    public abstract void h1(bu2 bu2Var);
}
