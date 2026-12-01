package com.google.android.gms.ads.rewardedinterstitial;

import android.app.Activity;
import android.content.Context;
import android.os.Bundle;
import com.google.android.gms.ads.AdRequest;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.OnPaidEventListener;
import com.google.android.gms.ads.OnUserEarnedRewardListener;
import com.google.android.gms.ads.ResponseInfo;
import com.google.android.gms.ads.admanager.AdManagerAdRequest;
import com.google.android.gms.ads.rewarded.OnAdMetadataChangedListener;
import com.google.android.gms.ads.rewarded.RewardItem;
import com.google.android.gms.ads.rewarded.ServerSideVerificationOptions;
import defpackage.e03;
import defpackage.ns2;
import defpackage.rs2;
import defpackage.ur2;
import defpackage.xs2;
import defpackage.xy2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class RewardedInterstitialAd {
    public static void load(final Context context, final String str, final AdRequest adRequest, final RewardedInterstitialAdLoadCallback rewardedInterstitialAdLoadCallback) {
        e03.h(context, "Context cannot be null.");
        e03.h(str, "AdUnitId cannot be null.");
        e03.h(adRequest, "AdRequest cannot be null.");
        e03.h(rewardedInterstitialAdLoadCallback, "LoadCallback cannot be null.");
        e03.e("#008 Must be called on the main UI thread.");
        ns2.a(context);
        if (((Boolean) xs2.zzk.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzld)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: xr2
                    @Override // java.lang.Runnable
                    public final void run() {
                        Context context2 = context;
                        String str2 = str;
                        AdRequest adRequest2 = adRequest;
                        try {
                            new xy2(context2, str2).a(adRequest2.a(), rewardedInterstitialAdLoadCallback);
                        } catch (IllegalStateException e) {
                            vx2.a(context2).e("RewardedInterstitialAd.load", e);
                        }
                    }
                });
                return;
            }
        }
        new xy2(context, str).a(adRequest.a(), rewardedInterstitialAdLoadCallback);
    }

    public abstract Bundle getAdMetadata();

    public abstract String getAdUnitId();

    public abstract FullScreenContentCallback getFullScreenContentCallback();

    public abstract OnAdMetadataChangedListener getOnAdMetadataChangedListener();

    public abstract OnPaidEventListener getOnPaidEventListener();

    public abstract ResponseInfo getResponseInfo();

    public abstract RewardItem getRewardItem();

    public abstract void setFullScreenContentCallback(FullScreenContentCallback fullScreenContentCallback);

    public abstract void setImmersiveMode(boolean z);

    public abstract void setOnAdMetadataChangedListener(OnAdMetadataChangedListener onAdMetadataChangedListener);

    public abstract void setOnPaidEventListener(OnPaidEventListener onPaidEventListener);

    public abstract void setServerSideVerificationOptions(ServerSideVerificationOptions serverSideVerificationOptions);

    public abstract void show(Activity activity, OnUserEarnedRewardListener onUserEarnedRewardListener);

    public static void load(final Context context, final String str, final AdManagerAdRequest adManagerAdRequest, final RewardedInterstitialAdLoadCallback rewardedInterstitialAdLoadCallback) {
        e03.h(context, "Context cannot be null.");
        e03.h(str, "AdUnitId cannot be null.");
        e03.h(adManagerAdRequest, "AdManagerAdRequest cannot be null.");
        e03.h(rewardedInterstitialAdLoadCallback, "LoadCallback cannot be null.");
        e03.e("#008 Must be called on the main UI thread.");
        ns2.a(context);
        if (((Boolean) xs2.zzk.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzld)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: rl2
                    @Override // java.lang.Runnable
                    public final void run() {
                        Context context2 = context;
                        String str2 = str;
                        AdManagerAdRequest adManagerAdRequest2 = adManagerAdRequest;
                        try {
                            new xy2(context2, str2).a(adManagerAdRequest2.a(), rewardedInterstitialAdLoadCallback);
                        } catch (IllegalStateException e) {
                            vx2.a(context2).e("RewardedInterstitialAdManager.load", e);
                        }
                    }
                });
                return;
            }
        }
        new xy2(context, str).a(adManagerAdRequest.a(), rewardedInterstitialAdLoadCallback);
    }
}
