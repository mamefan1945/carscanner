package defpackage;

import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.OnUserEarnedRewardListener;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class wy2 extends rq2 implements IInterface {
    public FullScreenContentCallback a;
    public OnUserEarnedRewardListener b;

    public wy2() {
        super("com.google.android.gms.ads.internal.rewarded.client.IRewardedAdCallback");
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        jy2 jy2Var;
        switch (i) {
            case 1:
                FullScreenContentCallback fullScreenContentCallback = this.a;
                if (fullScreenContentCallback != null) {
                    fullScreenContentCallback.onAdShowedFullScreenContent();
                }
                break;
            case 2:
                FullScreenContentCallback fullScreenContentCallback2 = this.a;
                if (fullScreenContentCallback2 != null) {
                    fullScreenContentCallback2.onAdDismissedFullScreenContent();
                }
                break;
            case 3:
                IBinder strongBinder = parcel.readStrongBinder();
                if (strongBinder == null) {
                    jy2Var = null;
                } else {
                    IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardItem");
                    jy2Var = iInterfaceQueryLocalInterface instanceof jy2 ? (jy2) iInterfaceQueryLocalInterface : new jy2(strongBinder);
                }
                sq2.b(parcel);
                OnUserEarnedRewardListener onUserEarnedRewardListener = this.b;
                if (onUserEarnedRewardListener != null) {
                    onUserEarnedRewardListener.onUserEarnedReward(new qw2(jy2Var, (byte) 5));
                }
                break;
            case 4:
                parcel.readInt();
                sq2.b(parcel);
                break;
            case 5:
                j73 j73Var = (j73) sq2.a(parcel, j73.CREATOR);
                sq2.b(parcel);
                FullScreenContentCallback fullScreenContentCallback3 = this.a;
                if (fullScreenContentCallback3 != null) {
                    fullScreenContentCallback3.onAdFailedToShowFullScreenContent(j73Var.a());
                }
                break;
            case 6:
                FullScreenContentCallback fullScreenContentCallback4 = this.a;
                if (fullScreenContentCallback4 != null) {
                    fullScreenContentCallback4.onAdImpression();
                }
                break;
            case 7:
                FullScreenContentCallback fullScreenContentCallback5 = this.a;
                if (fullScreenContentCallback5 != null) {
                    fullScreenContentCallback5.onAdClicked();
                }
                break;
            default:
                return false;
        }
        parcel2.writeNoException();
        return true;
    }
}
