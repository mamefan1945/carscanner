package com.google.ads.mediation;

import android.os.RemoteException;
import com.google.android.gms.ads.LoadAdError;
import com.google.android.gms.ads.interstitial.InterstitialAd;
import com.google.android.gms.ads.interstitial.InterstitialAdLoadCallback;
import defpackage.ao;
import defpackage.e03;
import defpackage.iz0;
import defpackage.j43;
import defpackage.li3;
import defpackage.tv2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class a extends InterstitialAdLoadCallback {
    public final AbstractAdViewAdapter a;
    public final iz0 b;

    public a(AbstractAdViewAdapter abstractAdViewAdapter, iz0 iz0Var) {
        this.a = abstractAdViewAdapter;
        this.b = iz0Var;
    }

    @Override // com.google.android.gms.ads.AdLoadCallback
    public final void onAdFailedToLoad(LoadAdError loadAdError) {
        ((ao) this.b).q(loadAdError);
    }

    @Override // com.google.android.gms.ads.AdLoadCallback
    public final void onAdLoaded(InterstitialAd interstitialAd) {
        InterstitialAd interstitialAd2 = interstitialAd;
        AbstractAdViewAdapter abstractAdViewAdapter = this.a;
        abstractAdViewAdapter.mInterstitialAd = interstitialAd2;
        iz0 iz0Var = this.b;
        interstitialAd2.setFullScreenContentCallback(new j43(abstractAdViewAdapter, iz0Var));
        ao aoVar = (ao) iz0Var;
        aoVar.getClass();
        e03.e("#008 Must be called on the main UI thread.");
        li3.b("Adapter called onAdLoaded.");
        try {
            ((tv2) aoVar.b).w();
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }
}
