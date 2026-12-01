package defpackage;

import android.app.Activity;
import android.content.Context;
import android.os.Bundle;
import android.os.RemoteException;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.OnPaidEventListener;
import com.google.android.gms.ads.OnUserEarnedRewardListener;
import com.google.android.gms.ads.ResponseInfo;
import com.google.android.gms.ads.rewarded.OnAdMetadataChangedListener;
import com.google.android.gms.ads.rewarded.RewardItem;
import com.google.android.gms.ads.rewarded.ServerSideVerificationOptions;
import com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd;
import com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAdLoadCallback;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xy2 extends RewardedInterstitialAd {
    public final String a;
    public final ly2 b;
    public final Context c;
    public final wy2 d;
    public FullScreenContentCallback e;
    public OnAdMetadataChangedListener f;
    public OnPaidEventListener g;
    public final long h = System.currentTimeMillis();

    public xy2(Context context, String str) {
        this.a = str;
        this.c = context.getApplicationContext();
        xq2 xq2Var = is2.e.b;
        nv2 nv2Var = new nv2();
        xq2Var.getClass();
        this.b = (ly2) new tl2(context, str, nv2Var).d(context, false);
        this.d = new wy2();
    }

    public final void a(j83 j83Var, RewardedInterstitialAdLoadCallback rewardedInterstitialAdLoadCallback) {
        try {
            ly2 ly2Var = this.b;
            if (ly2Var != null) {
                j83Var.m = this.h;
                pj3 pj3Var = pj3.zza;
                Context context = this.c;
                pj3Var.getClass();
                ly2Var.L0(pj3.a(context, j83Var), new qy2(rewardedInterstitialAdLoadCallback, this, (byte) 1));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final Bundle getAdMetadata() {
        try {
            ly2 ly2Var = this.b;
            if (ly2Var != null) {
                return ly2Var.zzb();
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
        return new Bundle();
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final String getAdUnitId() {
        return this.a;
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final FullScreenContentCallback getFullScreenContentCallback() {
        return this.e;
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final OnAdMetadataChangedListener getOnAdMetadataChangedListener() {
        return this.f;
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final OnPaidEventListener getOnPaidEventListener() {
        return this.g;
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final ResponseInfo getResponseInfo() {
        y63 y63VarB = null;
        try {
            ly2 ly2Var = this.b;
            if (ly2Var != null) {
                y63VarB = ly2Var.b();
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
        return new ResponseInfo(y63VarB);
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final RewardItem getRewardItem() {
        try {
            ly2 ly2Var = this.b;
            jy2 jy2VarI = ly2Var != null ? ly2Var.i() : null;
            if (jy2VarI != null) {
                return new qw2(jy2VarI, (byte) 5);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
        return RewardItem.DEFAULT_REWARD;
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final void setFullScreenContentCallback(FullScreenContentCallback fullScreenContentCallback) {
        this.e = fullScreenContentCallback;
        this.d.a = fullScreenContentCallback;
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final void setImmersiveMode(boolean z) {
        try {
            ly2 ly2Var = this.b;
            if (ly2Var != null) {
                ly2Var.m0(z);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final void setOnAdMetadataChangedListener(OnAdMetadataChangedListener onAdMetadataChangedListener) {
        this.f = onAdMetadataChangedListener;
        try {
            ly2 ly2Var = this.b;
            if (ly2Var != null) {
                ly2Var.a0(new tr2(onAdMetadataChangedListener));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final void setOnPaidEventListener(OnPaidEventListener onPaidEventListener) {
        this.g = onPaidEventListener;
        try {
            ly2 ly2Var = this.b;
            if (ly2Var != null) {
                ly2Var.t(new tr2(onPaidEventListener));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final void setServerSideVerificationOptions(ServerSideVerificationOptions serverSideVerificationOptions) {
        try {
            ly2 ly2Var = this.b;
            if (ly2Var != null) {
                ly2Var.v(new ry2(serverSideVerificationOptions));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.rewardedinterstitial.RewardedInterstitialAd
    public final void show(Activity activity, OnUserEarnedRewardListener onUserEarnedRewardListener) {
        wy2 wy2Var = this.d;
        wy2Var.b = onUserEarnedRewardListener;
        ly2 ly2Var = this.b;
        if (ly2Var != null) {
            try {
                ly2Var.C(wy2Var);
                ly2Var.k0(new m81(activity));
            } catch (RemoteException e) {
                li3.g("#007 Could not call remote method.", e);
            }
        }
    }
}
