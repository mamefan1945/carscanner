package com.google.ads.mediation;

import android.content.Context;
import android.os.Bundle;
import android.os.RemoteException;
import android.view.View;
import androidx.exifinterface.media.ExifInterface;
import com.google.ads.mediation.admob.AdMobAdapter;
import com.google.android.gms.ads.AdLoader;
import com.google.android.gms.ads.AdRequest;
import com.google.android.gms.ads.AdSize;
import com.google.android.gms.ads.AdView;
import com.google.android.gms.ads.VideoController;
import com.google.android.gms.ads.VideoOptions;
import com.google.android.gms.ads.formats.NativeAdOptions;
import com.google.android.gms.ads.interstitial.InterstitialAd;
import com.google.android.gms.ads.mediation.MediationBannerAdapter;
import com.google.android.gms.ads.mediation.MediationInterstitialAdapter;
import com.google.android.gms.ads.mediation.MediationNativeAdapter;
import defpackage.ao;
import defpackage.bz0;
import defpackage.dw2;
import defpackage.e91;
import defpackage.ea3;
import defpackage.eu2;
import defpackage.fz0;
import defpackage.ht2;
import defpackage.is2;
import defpackage.iz0;
import defpackage.ku2;
import defpackage.kz0;
import defpackage.li3;
import defpackage.o73;
import defpackage.q21;
import defpackage.ql2;
import defpackage.r21;
import defpackage.r73;
import defpackage.tb3;
import defpackage.ux2;
import defpackage.yr2;
import java.util.ArrayList;
import java.util.HashMap;
import java.util.Iterator;
import java.util.Set;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class AbstractAdViewAdapter implements MediationBannerAdapter, MediationInterstitialAdapter, MediationNativeAdapter, e91, ql2 {
    public static final String AD_UNIT_ID_PARAMETER = "pubid";
    private AdLoader adLoader;
    protected AdView mAdView;
    protected InterstitialAd mInterstitialAd;

    public AdRequest buildAdRequest(Context context, bz0 bz0Var, Bundle bundle, Bundle bundle2) {
        AdRequest.Builder builder = new AdRequest.Builder();
        Set setD = bz0Var.d();
        if (setD != null) {
            Iterator it = setD.iterator();
            while (it.hasNext()) {
                builder.addKeyword((String) it.next());
            }
        }
        if (bz0Var.c()) {
            ea3 ea3Var = is2.e.a;
            builder.zza(ea3.m(context));
        }
        if (bz0Var.a() != -1) {
            builder.zzd(bz0Var.a() == 1);
        }
        builder.zzb(bz0Var.b());
        builder.addNetworkExtrasBundle(AdMobAdapter.class, buildExtrasBundle(bundle, bundle2));
        return builder.build();
    }

    public abstract Bundle buildExtrasBundle(Bundle bundle, Bundle bundle2);

    public String getAdUnitId(Bundle bundle) {
        return bundle.getString(AD_UNIT_ID_PARAMETER);
    }

    @Override // com.google.android.gms.ads.mediation.MediationBannerAdapter
    public View getBannerView() {
        return this.mAdView;
    }

    public InterstitialAd getInterstitialAd() {
        return this.mInterstitialAd;
    }

    @Override // defpackage.ql2
    public r73 getVideoController() {
        r73 r73Var;
        AdView adView = this.mAdView;
        if (adView == null) {
            return null;
        }
        VideoController videoControllerZza = adView.zza();
        synchronized (videoControllerZza.a) {
            r73Var = videoControllerZza.b;
        }
        return r73Var;
    }

    public AdLoader.Builder newAdLoader(Context context, String str) {
        return new AdLoader.Builder(context, str);
    }

    @Override // com.google.android.gms.ads.mediation.MediationBannerAdapter, defpackage.cz0, com.google.android.gms.ads.mediation.MediationInterstitialAdapter, com.google.android.gms.ads.mediation.MediationNativeAdapter
    public void onDestroy() {
        AdView adView = this.mAdView;
        if (adView != null) {
            adView.destroy();
            this.mAdView = null;
        }
        if (this.mInterstitialAd != null) {
            this.mInterstitialAd = null;
        }
        if (this.adLoader != null) {
            this.adLoader = null;
        }
    }

    @Override // defpackage.e91
    public void onImmersiveModeUpdated(boolean z) {
        InterstitialAd interstitialAd = this.mInterstitialAd;
        if (interstitialAd != null) {
            interstitialAd.setImmersiveMode(z);
        }
    }

    @Override // com.google.android.gms.ads.mediation.MediationBannerAdapter, defpackage.cz0, com.google.android.gms.ads.mediation.MediationInterstitialAdapter, com.google.android.gms.ads.mediation.MediationNativeAdapter
    public void onPause() {
        AdView adView = this.mAdView;
        if (adView != null) {
            adView.pause();
        }
    }

    @Override // com.google.android.gms.ads.mediation.MediationBannerAdapter, defpackage.cz0, com.google.android.gms.ads.mediation.MediationInterstitialAdapter, com.google.android.gms.ads.mediation.MediationNativeAdapter
    public void onResume() {
        AdView adView = this.mAdView;
        if (adView != null) {
            adView.resume();
        }
    }

    @Override // com.google.android.gms.ads.mediation.MediationBannerAdapter
    public void requestBannerAd(Context context, fz0 fz0Var, Bundle bundle, AdSize adSize, bz0 bz0Var, Bundle bundle2) {
        AdView adView = new AdView(context);
        this.mAdView = adView;
        adView.setAdSize(new AdSize(adSize.getWidth(), adSize.getHeight()));
        this.mAdView.setAdUnitId(getAdUnitId(bundle));
        this.mAdView.setAdListener(new yr2(this, fz0Var));
        this.mAdView.loadAd(buildAdRequest(context, bz0Var, bundle2, bundle));
    }

    @Override // com.google.android.gms.ads.mediation.MediationInterstitialAdapter
    public void requestInterstitialAd(Context context, iz0 iz0Var, Bundle bundle, bz0 bz0Var, Bundle bundle2) {
        InterstitialAd.load(context, getAdUnitId(bundle), buildAdRequest(context, bz0Var, bundle2, bundle), new a(this, iz0Var));
    }

    /* JADX WARN: Code duplicated, block: B:26:0x00ad  */
    @Override // com.google.android.gms.ads.mediation.MediationNativeAdapter
    public void requestNativeAd(Context context, kz0 kz0Var, Bundle bundle, r21 r21Var, Bundle bundle2) {
        NativeAdOptions nativeAdOptions;
        com.google.android.gms.ads.nativead.NativeAdOptions nativeAdOptionsBuild;
        o73 o73Var = new o73(this, kz0Var);
        AdLoader.Builder builderWithAdListener = newAdLoader(context, bundle.getString(AD_UNIT_ID_PARAMETER)).withAdListener(o73Var);
        dw2 dw2Var = (dw2) r21Var;
        dw2Var.getClass();
        q21 q21Var = new q21();
        q21Var.a = false;
        q21Var.b = -1;
        q21Var.c = 0;
        q21Var.d = false;
        q21Var.f = 1;
        q21Var.g = false;
        ht2 ht2Var = dw2Var.d;
        int i = 3;
        if (ht2Var == null) {
            nativeAdOptions = new NativeAdOptions(q21Var);
        } else {
            int i2 = ht2Var.zza;
            if (i2 == 2) {
                q21Var.f = ht2Var.zze;
            } else {
                if (i2 != 3) {
                    if (i2 == 4) {
                        q21Var.g = ht2Var.zzg;
                        q21Var.c = ht2Var.zzh;
                    }
                }
                tb3 tb3Var = ht2Var.zzf;
                if (tb3Var != null) {
                    q21Var.e = new VideoOptions(tb3Var);
                }
                q21Var.f = ht2Var.zze;
            }
            q21Var.a = ht2Var.zzb;
            q21Var.b = ht2Var.zzc;
            q21Var.d = ht2Var.zzd;
            nativeAdOptions = new NativeAdOptions(q21Var);
        }
        builderWithAdListener.zzc(nativeAdOptions);
        ux2 ux2Var = builderWithAdListener.b;
        dw2 dw2Var2 = (dw2) r21Var;
        HashMap map = dw2Var2.g;
        ArrayList arrayList = dw2Var2.e;
        ht2 ht2Var2 = dw2Var2.d;
        com.google.android.gms.ads.nativead.NativeAdOptions.Builder builder = new com.google.android.gms.ads.nativead.NativeAdOptions.Builder();
        if (ht2Var2 == null) {
            nativeAdOptionsBuild = builder.build();
        } else {
            int i3 = ht2Var2.zza;
            if (i3 == 2) {
                builder.setAdChoicesPlacement(ht2Var2.zze);
            } else {
                if (i3 != 3) {
                    if (i3 == 4) {
                        builder.setRequestCustomMuteThisAd(ht2Var2.zzg);
                        builder.setMediaAspectRatio(ht2Var2.zzh);
                        builder.enableCustomClickGestureDirection(ht2Var2.zzi, ht2Var2.zzj);
                        int i4 = ht2Var2.zzk;
                        if (i4 == 0) {
                            i = 1;
                        } else if (i4 != 2) {
                            if (i4 == 1) {
                                i = 2;
                            } else {
                                i = 1;
                            }
                        }
                        builder.zzi(i);
                    }
                }
                tb3 tb3Var2 = ht2Var2.zzf;
                if (tb3Var2 != null) {
                    builder.setVideoOptions(new VideoOptions(tb3Var2));
                }
                builder.setAdChoicesPlacement(ht2Var2.zze);
            }
            builder.setReturnUrlsForImageAssets(ht2Var2.zzb);
            builder.setRequestMultipleImages(ht2Var2.zzd);
            nativeAdOptionsBuild = builder.build();
        }
        builderWithAdListener.withNativeAdOptions(nativeAdOptionsBuild);
        if (arrayList.contains("6")) {
            try {
                ux2Var.n(new ku2(o73Var));
            } catch (RemoteException e) {
                li3.f("Failed to add google native ad listener", e);
            }
        }
        if (arrayList.contains(ExifInterface.GPS_MEASUREMENT_3D)) {
            for (String str : map.keySet()) {
                eu2 eu2Var = null;
                o73 o73Var2 = true != ((Boolean) map.get(str)).booleanValue() ? null : o73Var;
                ao aoVar = new ao(o73Var, o73Var2);
                try {
                    eu2 eu2Var2 = new eu2(aoVar, (byte) 1);
                    if (o73Var2 != null) {
                        eu2Var = new eu2(aoVar, (byte) 0);
                    }
                    try {
                        ux2Var.P(str, eu2Var2, eu2Var);
                    } catch (RemoteException e2) {
                        e = e2;
                        li3.f("Failed to add custom template ad listener", e);
                    }
                } catch (RemoteException e3) {
                    e = e3;
                }
            }
        }
        AdLoader adLoaderBuild = builderWithAdListener.build();
        this.adLoader = adLoaderBuild;
        adLoaderBuild.loadAd(buildAdRequest(context, r21Var, bundle2, bundle));
    }

    @Override // com.google.android.gms.ads.mediation.MediationInterstitialAdapter
    public void showInterstitial() {
        InterstitialAd interstitialAd = this.mInterstitialAd;
        if (interstitialAd != null) {
            interstitialAd.show(null);
        }
    }
}
