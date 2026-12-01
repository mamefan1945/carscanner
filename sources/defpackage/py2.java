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
import com.google.android.gms.ads.rewarded.RewardedAd;
import com.google.android.gms.ads.rewarded.RewardedAdLoadCallback;
import com.google.android.gms.ads.rewarded.ServerSideVerificationOptions;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class py2 extends RewardedAd {
    public final String a;
    public final ly2 b;
    public final Context c;
    public final wy2 d;
    public OnAdMetadataChangedListener e;
    public OnPaidEventListener f;
    public FullScreenContentCallback g;
    public final long h;

    public py2(Context context, String str) {
        xq2 xq2Var = is2.e.b;
        nv2 nv2Var = new nv2();
        xq2Var.getClass();
        this(context, str, (ly2) new tl2(context, str, nv2Var).d(context, false));
    }

    public final void a(j83 j83Var, RewardedAdLoadCallback rewardedAdLoadCallback) {
        try {
            ly2 ly2Var = this.b;
            if (ly2Var != null) {
                j83Var.m = this.h;
                pj3 pj3Var = pj3.zza;
                Context context = this.c;
                pj3Var.getClass();
                ly2Var.v0(pj3.a(context, j83Var), new qy2(rewardedAdLoadCallback, this, (byte) 0));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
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

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
    public final String getAdUnitId() {
        return this.a;
    }

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
    public final FullScreenContentCallback getFullScreenContentCallback() {
        return this.g;
    }

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
    public final OnAdMetadataChangedListener getOnAdMetadataChangedListener() {
        return this.e;
    }

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
    public final OnPaidEventListener getOnPaidEventListener() {
        return this.f;
    }

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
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

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
    public final RewardItem getRewardItem() {
        try {
            ly2 ly2Var = this.b;
            jy2 jy2VarI = ly2Var != null ? ly2Var.i() : null;
            return jy2VarI == null ? RewardItem.DEFAULT_REWARD : new qw2(jy2VarI, (byte) 5);
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            return RewardItem.DEFAULT_REWARD;
        }
    }

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
    public final void setFullScreenContentCallback(FullScreenContentCallback fullScreenContentCallback) {
        this.g = fullScreenContentCallback;
        this.d.a = fullScreenContentCallback;
    }

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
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

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
    public final void setOnAdMetadataChangedListener(OnAdMetadataChangedListener onAdMetadataChangedListener) {
        try {
            this.e = onAdMetadataChangedListener;
            ly2 ly2Var = this.b;
            if (ly2Var != null) {
                ly2Var.a0(new tr2(onAdMetadataChangedListener));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
    public final void setOnPaidEventListener(OnPaidEventListener onPaidEventListener) {
        try {
            this.f = onPaidEventListener;
            ly2 ly2Var = this.b;
            if (ly2Var != null) {
                ly2Var.t(new tr2(onPaidEventListener));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
    public final void setServerSideVerificationOptions(ServerSideVerificationOptions serverSideVerificationOptions) {
        if (serverSideVerificationOptions != null) {
            try {
                ly2 ly2Var = this.b;
                if (ly2Var != null) {
                    ly2Var.v(new ry2(serverSideVerificationOptions));
                }
            } catch (RemoteException e) {
                li3.g("#007 Could not call remote method.", e);
            }
        }
    }

    @Override // com.google.android.gms.ads.rewarded.RewardedAd
    public final void show(Activity activity, OnUserEarnedRewardListener onUserEarnedRewardListener) {
        wy2 wy2Var = this.d;
        wy2Var.b = onUserEarnedRewardListener;
        if (activity == null) {
            li3.e("The activity for show is null, will proceed with show using the context provided when loading the ad.");
        }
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

    public py2(Context context, String str, ly2 ly2Var) {
        this.h = System.currentTimeMillis();
        this.c = context.getApplicationContext();
        this.a = str;
        this.b = ly2Var;
        this.d = new wy2();
    }
}
