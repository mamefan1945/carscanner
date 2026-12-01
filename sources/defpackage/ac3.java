package defpackage;

import android.os.Parcel;
import com.google.android.gms.ads.AdListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ac3 extends rq2 implements tu2 {
    public final AdListener a;

    public ac3(AdListener adListener) {
        super("com.google.android.gms.ads.internal.client.IAdListener");
        this.a = adListener;
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        AdListener adListener = this.a;
        switch (i) {
            case 1:
                if (adListener != null) {
                    adListener.onAdClosed();
                }
                break;
            case 2:
                parcel.readInt();
                sq2.b(parcel);
                break;
            case 3:
                break;
            case 4:
                if (adListener != null) {
                    adListener.onAdLoaded();
                }
                break;
            case 5:
                if (adListener != null) {
                    adListener.onAdOpened();
                }
                break;
            case 6:
                if (adListener != null) {
                    adListener.onAdClicked();
                }
                break;
            case 7:
                if (adListener != null) {
                    adListener.onAdImpression();
                }
                break;
            case 8:
                j73 j73Var = (j73) sq2.a(parcel, j73.CREATOR);
                sq2.b(parcel);
                if (adListener != null) {
                    adListener.onAdFailedToLoad(j73Var.b());
                }
                break;
            case 9:
                if (adListener != null) {
                    adListener.onAdSwipeGestureClicked();
                }
                break;
            default:
                return false;
        }
        parcel2.writeNoException();
        return true;
    }

    @Override // defpackage.tu2
    public final void j() {
    }
}
