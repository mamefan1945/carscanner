package defpackage;

import android.app.Activity;
import android.content.Context;
import android.os.RemoteException;
import com.google.android.gms.ads.AdLoadCallback;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.MobileAds;
import com.google.android.gms.ads.OnPaidEventListener;
import com.google.android.gms.ads.ResponseInfo;
import com.google.android.gms.ads.interstitial.InterstitialAd;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class fv2 extends InterstitialAd {
    public final Context a;
    public final pj3 b;
    public final yy2 c;
    public final String d;
    public final long e;
    public FullScreenContentCallback f;
    public OnPaidEventListener g;

    public fv2(Context context, String str) {
        nv2 nv2Var = new nv2();
        this.e = System.currentTimeMillis();
        this.a = context;
        this.d = str;
        this.b = pj3.zza;
        xq2 xq2Var = is2.e.b;
        hk3 hk3Var = new hk3("interstitial_mb", 0, 0, true, 0, 0, null, false, false, false, false, false, false, false, false);
        xq2Var.getClass();
        this.c = (yy2) new zo2(xq2Var, context, hk3Var, str, nv2Var).d(context, false);
    }

    public final void a(j83 j83Var, AdLoadCallback adLoadCallback) {
        try {
            yy2 yy2Var = this.c;
            if (yy2Var != null) {
                j83Var.m = this.e;
                pj3 pj3Var = this.b;
                Context context = this.a;
                pj3Var.getClass();
                yy2Var.I(pj3.a(context, j83Var), new bd3(adLoadCallback, this));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            adLoadCallback.onAdFailedToLoad(new LoadAdError(0, "Internal Error.", MobileAds.ERROR_DOMAIN, null, null));
        }
    }

    @Override // com.google.android.gms.ads.interstitial.InterstitialAd
    public final String getAdUnitId() {
        return this.d;
    }

    @Override // com.google.android.gms.ads.interstitial.InterstitialAd
    public final FullScreenContentCallback getFullScreenContentCallback() {
        return this.f;
    }

    @Override // com.google.android.gms.ads.interstitial.InterstitialAd
    public final OnPaidEventListener getOnPaidEventListener() {
        return this.g;
    }

    @Override // com.google.android.gms.ads.interstitial.InterstitialAd
    public final ResponseInfo getResponseInfo() {
        y63 y63VarF = null;
        try {
            yy2 yy2Var = this.c;
            if (yy2Var != null) {
                y63VarF = yy2Var.f();
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
        return new ResponseInfo(y63VarF);
    }

    @Override // com.google.android.gms.ads.interstitial.InterstitialAd
    public final void setFullScreenContentCallback(FullScreenContentCallback fullScreenContentCallback) {
        try {
            this.f = fullScreenContentCallback;
            yy2 yy2Var = this.c;
            if (yy2Var != null) {
                yy2Var.D0(new er2(fullScreenContentCallback));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.interstitial.InterstitialAd
    public final void setImmersiveMode(boolean z) {
        try {
            yy2 yy2Var = this.c;
            if (yy2Var != null) {
                yy2Var.G0(z);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.interstitial.InterstitialAd
    public final void setOnPaidEventListener(OnPaidEventListener onPaidEventListener) {
        try {
            this.g = onPaidEventListener;
            yy2 yy2Var = this.c;
            if (yy2Var != null) {
                yy2Var.S(new tr2(onPaidEventListener));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    @Override // com.google.android.gms.ads.interstitial.InterstitialAd
    public final void show(Activity activity) {
        if (activity == null) {
            li3.e("The activity for show is null, will proceed with show using the context provided when loading the ad.");
        }
        try {
            yy2 yy2Var = this.c;
            if (yy2Var != null) {
                yy2Var.Q(new m81(activity));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    public fv2(Context context, String str, yy2 yy2Var) {
        new nv2();
        this.e = System.currentTimeMillis();
        this.a = context;
        this.d = str;
        this.b = pj3.zza;
        this.c = yy2Var;
    }
}
