package com.google.android.gms.ads.rewarded;

import android.app.Activity;
import android.content.Context;
import android.os.Bundle;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.AdRequest;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.OnPaidEventListener;
import com.google.android.gms.ads.OnUserEarnedRewardListener;
import com.google.android.gms.ads.ResponseInfo;
import com.google.android.gms.ads.admanager.AdManagerAdRequest;
import defpackage.e03;
import defpackage.hb3;
import defpackage.ky2;
import defpackage.li3;
import defpackage.ly2;
import defpackage.ns2;
import defpackage.py2;
import defpackage.q03;
import defpackage.rs2;
import defpackage.sq2;
import defpackage.ur2;
import defpackage.uy1;
import defpackage.xs2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class RewardedAd {
    public static boolean isAdAvailable(Context context, String str) {
        e03.h(context, "Context cannot be null.");
        e03.h(str, "AdUnitId cannot be null.");
        try {
            q03 q03VarO = uy1.o(context);
            Parcel parcelI1 = q03VarO.i1();
            parcelI1.writeString(str);
            Parcel parcelM1 = q03VarO.m1(parcelI1, 2);
            ClassLoader classLoader = sq2.a;
            boolean z = parcelM1.readInt() != 0;
            parcelM1.recycle();
            return z;
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            return false;
        }
    }

    public static void load(final Context context, final String str, final AdManagerAdRequest adManagerAdRequest, final RewardedAdLoadCallback rewardedAdLoadCallback) {
        e03.h(context, "Context cannot be null.");
        e03.h(str, "AdUnitId cannot be null.");
        e03.h(adManagerAdRequest, "AdManagerAdRequest cannot be null.");
        e03.h(rewardedAdLoadCallback, "LoadCallback cannot be null.");
        e03.e("#008 Must be called on the main UI thread.");
        ns2.a(context);
        if (((Boolean) xs2.zzk.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzld)).booleanValue()) {
                li3.b("Loading on background thread");
                ur2.zzb.execute(new Runnable() { // from class: wr2
                    @Override // java.lang.Runnable
                    public final void run() {
                        Context context2 = context;
                        String str2 = str;
                        AdManagerAdRequest adManagerAdRequest2 = adManagerAdRequest;
                        try {
                            new py2(context2, str2).a(adManagerAdRequest2.a(), rewardedAdLoadCallback);
                        } catch (IllegalStateException e) {
                            vx2.a(context2).e("RewardedAd.loadAdManager", e);
                        }
                    }
                });
                return;
            }
        }
        li3.b("Loading on UI thread");
        new py2(context, str).a(adManagerAdRequest.a(), rewardedAdLoadCallback);
    }

    public static RewardedAd pollAd(Context context, String str) {
        ly2 ky2Var;
        e03.h(context, "Context cannot be null.");
        e03.h(str, "AdUnitId cannot be null.");
        try {
            q03 q03VarO = uy1.o(context);
            Parcel parcelI1 = q03VarO.i1();
            parcelI1.writeString(str);
            Parcel parcelM1 = q03VarO.m1(parcelI1, 3);
            IBinder strongBinder = parcelM1.readStrongBinder();
            int i = hb3.a;
            if (strongBinder == null) {
                ky2Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.rewarded.client.IRewardedAd");
                ky2Var = iInterfaceQueryLocalInterface instanceof ly2 ? (ly2) iInterfaceQueryLocalInterface : new ky2(strongBinder);
            }
            parcelM1.recycle();
            if (ky2Var != null) {
                return new py2(context, str, ky2Var);
            }
            li3.g("Failed to obtain a Rewarded Ad from the preloader.", null);
            return null;
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            return null;
        }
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

    public static void load(final Context context, final String str, final AdRequest adRequest, final RewardedAdLoadCallback rewardedAdLoadCallback) {
        e03.h(context, "Context cannot be null.");
        e03.h(str, "AdUnitId cannot be null.");
        e03.h(adRequest, "AdRequest cannot be null.");
        e03.h(rewardedAdLoadCallback, "LoadCallback cannot be null.");
        e03.e("#008 Must be called on the main UI thread.");
        ns2.a(context);
        if (((Boolean) xs2.zzk.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzld)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: vz2
                    @Override // java.lang.Runnable
                    public final void run() {
                        Context context2 = context;
                        String str2 = str;
                        AdRequest adRequest2 = adRequest;
                        try {
                            new py2(context2, str2).a(adRequest2.a(), rewardedAdLoadCallback);
                        } catch (IllegalStateException e) {
                            vx2.a(context2).e("RewardedAd.load", e);
                        }
                    }
                });
                return;
            }
        }
        li3.b("Loading on UI thread");
        new py2(context, str).a(adRequest.a(), rewardedAdLoadCallback);
    }
}
