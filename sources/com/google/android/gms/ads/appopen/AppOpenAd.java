package com.google.android.gms.ads.appopen;

import android.app.Activity;
import android.content.Context;
import android.os.IBinder;
import android.os.IInterface;
import android.os.Parcel;
import android.os.RemoteException;
import com.google.android.gms.ads.AdLoadCallback;
import com.google.android.gms.ads.AdRequest;
import com.google.android.gms.ads.FullScreenContentCallback;
import com.google.android.gms.ads.OnPaidEventListener;
import com.google.android.gms.ads.ResponseInfo;
import defpackage.dr2;
import defpackage.e03;
import defpackage.fr2;
import defpackage.gr2;
import defpackage.hr2;
import defpackage.jr2;
import defpackage.li3;
import defpackage.ns2;
import defpackage.q03;
import defpackage.rs2;
import defpackage.sq2;
import defpackage.ur2;
import defpackage.uy1;
import defpackage.xs2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class AppOpenAd {

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static abstract class AppOpenAdLoadCallback extends AdLoadCallback<AppOpenAd> {
    }

    public static boolean isAdAvailable(Context context, String str) {
        try {
            q03 q03VarO = uy1.o(context);
            Parcel parcelI1 = q03VarO.i1();
            parcelI1.writeString(str);
            Parcel parcelM1 = q03VarO.m1(parcelI1, 4);
            ClassLoader classLoader = sq2.a;
            boolean z = parcelM1.readInt() != 0;
            parcelM1.recycle();
            return z;
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            return false;
        }
    }

    public static void load(final Context context, final String str, final AdRequest adRequest, final AppOpenAdLoadCallback appOpenAdLoadCallback) {
        e03.h(context, "Context cannot be null.");
        e03.h(str, "adUnitId cannot be null.");
        e03.h(adRequest, "AdRequest cannot be null.");
        e03.e("#008 Must be called on the main UI thread.");
        ns2.a(context);
        if (((Boolean) xs2.zzd.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzld)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: nl2
                    @Override // java.lang.Runnable
                    public final void run() {
                        Context context2 = context;
                        String str2 = str;
                        AdRequest adRequest2 = adRequest;
                        try {
                            new jr2(context2, str2, adRequest2.a(), appOpenAdLoadCallback).a();
                        } catch (IllegalStateException e) {
                            vx2.a(context2).e("AppOpenAd.load", e);
                        }
                    }
                });
                return;
            }
        }
        new jr2(context, str, adRequest.a(), appOpenAdLoadCallback).a();
    }

    public static AppOpenAd pollAd(Context context, String str) {
        hr2 fr2Var;
        try {
            q03 q03VarO = uy1.o(context);
            Parcel parcelI1 = q03VarO.i1();
            parcelI1.writeString(str);
            Parcel parcelM1 = q03VarO.m1(parcelI1, 5);
            IBinder strongBinder = parcelM1.readStrongBinder();
            int i = gr2.a;
            if (strongBinder == null) {
                fr2Var = null;
            } else {
                IInterface iInterfaceQueryLocalInterface = strongBinder.queryLocalInterface("com.google.android.gms.ads.internal.appopen.client.IAppOpenAd");
                fr2Var = iInterfaceQueryLocalInterface instanceof hr2 ? (hr2) iInterfaceQueryLocalInterface : new fr2(strongBinder);
            }
            parcelM1.recycle();
            if (fr2Var != null) {
                return new dr2(fr2Var, str);
            }
            li3.g("Failed to obtain an App Open ad from the preloader.", null);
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
