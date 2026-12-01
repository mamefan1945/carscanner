package com.google.android.gms.ads.interstitial;

import android.app.Activity;
import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.AdRequest;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.OnPaidEventListener;
import com.google.android.gms.ads.ResponseInfo;
import defpackage.e03;
import defpackage.ey2;
import defpackage.fv2;
import defpackage.li3;
import defpackage.ns2;
import defpackage.q03;
import defpackage.rs2;
import defpackage.sq2;
import defpackage.ur2;
import defpackage.uy1;
import defpackage.xs2;
import defpackage.yy2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class InterstitialAd {
    public static boolean isAdAvailable(Context context, String str) {
        try {
            q03 q03VarO = uy1.o(context);
            Parcel parcelI1 = q03VarO.i1();
            parcelI1.writeString(str);
            Parcel parcelM1 = q03VarO.m1(parcelI1, 6);
            ClassLoader classLoader = sq2.a;
            boolean z = parcelM1.readInt() != 0;
            parcelM1.recycle();
            return z;
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            return false;
        }
    }

    public static void load(final Context context, final String str, final AdRequest adRequest, final InterstitialAdLoadCallback interstitialAdLoadCallback) {
        e03.h(context, "Context cannot be null.");
        e03.h(str, "AdUnitId cannot be null.");
        e03.h(adRequest, "AdRequest cannot be null.");
        e03.h(interstitialAdLoadCallback, "LoadCallback cannot be null.");
        e03.e("#008 Must be called on the main UI thread.");
        ns2.a(context);
        if (((Boolean) xs2.zzi.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzld)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: pl2
                    @Override // java.lang.Runnable
                    public final void run() {
                        Context context2 = context;
                        String str2 = str;
                        AdRequest adRequest2 = adRequest;
                        try {
                            new fv2(context2, str2).a(adRequest2.a(), interstitialAdLoadCallback);
                        } catch (IllegalStateException e) {
                            vx2.a(context2).e("InterstitialAd.load", e);
                        }
                    }
                });
                return;
            }
        }
        new fv2(context, str).a(adRequest.a(), interstitialAdLoadCallback);
    }

    public static InterstitialAd pollAd(Context context, String str) {
        yy2 ey2Var;
        try {
            q03 q03VarO = uy1.o(context);
            Parcel parcelI1 = q03VarO.i1();
            parcelI1.writeString(str);
            Parcel parcelM1 = q03VarO.m1(parcelI1, 7);
            IBinder strongBinder = parcelM1.readStrongBinder();
            if (strongBinder == null) {
                ey2Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.client.IAdManager");
                ey2Var = iInterfaceQueryLocalInterface instanceof yy2 ? (yy2) iInterfaceQueryLocalInterface : new ey2(strongBinder);
            }
            parcelM1.recycle();
            if (ey2Var != null) {
                return new fv2(context, str, ey2Var);
            }
            li3.g("Failed to obtain an Interstitial Ad from the preloader.", null);
            return null;
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            return null;
        }
    }

    public abstract String getAdUnitId();

    public abstract FullScreenContentCallback getFullScreenContentCallback();

    public abstract OnPaidEventListener getOnPaidEventListener();

    public abstract ResponseInfo getResponseInfo();

    public abstract void setFullScreenContentCallback(FullScreenContentCallback fullScreenContentCallback);

    public abstract void setImmersiveMode(boolean z);

    public abstract void setOnPaidEventListener(OnPaidEventListener onPaidEventListener);

    public abstract void show(Activity activity);
}
