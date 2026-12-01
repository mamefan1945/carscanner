package defpackage;

import android.os.Parcel;
import com.google.android.gms.ads.AdLoadCallback;
import com.google.android.gms.ads.rewarded.RewardedAdLoadCallback;
import com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAdLoadCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class qy2 extends rq2 implements oy2 {
    public final /* synthetic */ byte a;
    public final AdLoadCallback b;
    public final Object c;

    /* JADX WARN: 'super' call moved to the top of the method (can break code semantics) */
    public qy2(AdLoadCallback adLoadCallback, Object obj, byte b) {
        super("com.google.android.gms.ads.internal.rewarded.client.IRewardedAdLoadCallback");
        this.a = b;
        this.b = adLoadCallback;
        this.c = obj;
    }

    @Override // defpackage.oy2
    public final void H0(j73 j73Var) {
        byte b = this.a;
        AdLoadCallback adLoadCallback = this.b;
        switch (b) {
            case 0:
                RewardedAdLoadCallback rewardedAdLoadCallback = (RewardedAdLoadCallback) adLoadCallback;
                if (rewardedAdLoadCallback != null) {
                    rewardedAdLoadCallback.onAdFailedToLoad(j73Var.b());
                }
                break;
            default:
                RewardedInterstitialAdLoadCallback rewardedInterstitialAdLoadCallback = (RewardedInterstitialAdLoadCallback) adLoadCallback;
                if (rewardedInterstitialAdLoadCallback != null) {
                    rewardedInterstitialAdLoadCallback.onAdFailedToLoad(j73Var.b());
                }
                break;
        }
    }

    @Override // defpackage.oy2
    public final void e() {
        xy2 xy2Var;
        byte b = this.a;
        Object obj = this.c;
        AdLoadCallback adLoadCallback = this.b;
        switch (b) {
            case 0:
                RewardedAdLoadCallback rewardedAdLoadCallback = (RewardedAdLoadCallback) adLoadCallback;
                if (rewardedAdLoadCallback != null) {
                    rewardedAdLoadCallback.onAdLoaded((py2) obj);
                }
                break;
            default:
                RewardedInterstitialAdLoadCallback rewardedInterstitialAdLoadCallback = (RewardedInterstitialAdLoadCallback) adLoadCallback;
                if (rewardedInterstitialAdLoadCallback != null && (xy2Var = (xy2) obj) != null) {
                    rewardedInterstitialAdLoadCallback.onAdLoaded(xy2Var);
                    break;
                }
                break;
        }
    }

    @Override // defpackage.rq2
    public final boolean g1(int i, Parcel parcel, Parcel parcel2) {
        if (i == 1) {
            e();
        } else if (i == 2) {
            parcel.readInt();
            sq2.b(parcel);
            j();
        } else {
            if (i != 3) {
                return false;
            }
            j73 j73Var = (j73) sq2.a(parcel, j73.CREATOR);
            sq2.b(parcel);
            H0(j73Var);
        }
        parcel2.writeNoException();
        return true;
    }

    @Override // defpackage.oy2
    public final void j() {
        byte b = this.a;
    }

    private final void h1() {
    }

    private final void i1() {
    }
}
