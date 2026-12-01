package com.google.android.gms.ads;

import android.content.Context;
import android.os.RemoteException;
import com.google.android.gms.ads.AdLoader;
import com.google.android.gms.ads.admanager.AdManagerAdRequest;
import com.google.android.gms.ads.formats.AdManagerAdViewOptions;
import com.google.android.gms.ads.formats.OnAdManagerAdViewLoadedListener;
import com.google.android.gms.ads.nativead.NativeAd;
import com.google.android.gms.ads.nativead.NativeAdOptions;
import defpackage.ac3;
import defpackage.e03;
import defpackage.gp2;
import defpackage.hk3;
import defpackage.ht2;
import defpackage.is2;
import defpackage.j83;
import defpackage.jj1;
import defpackage.jw2;
import defpackage.li3;
import defpackage.na3;
import defpackage.ns2;
import defpackage.nv2;
import defpackage.pj3;
import defpackage.qa3;
import defpackage.rs2;
import defpackage.tb3;
import defpackage.tr2;
import defpackage.ur2;
import defpackage.ux2;
import defpackage.xq2;
import defpackage.xs2;
import defpackage.zw2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class AdLoader {
    public final pj3 a;
    public final Context b;
    public final jw2 c;

    /* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
    public static class Builder {
        public final Context a;
        public final ux2 b;

        public Builder(Context context, String str) {
            e03.h(context, "context cannot be null");
            xq2 xq2Var = is2.e.b;
            nv2 nv2Var = new nv2();
            xq2Var.getClass();
            ux2 ux2Var = (ux2) new gp2(xq2Var, context, str, nv2Var).d(context, false);
            this.a = context;
            this.b = ux2Var;
        }

        public AdLoader build() {
            Context context = this.a;
            try {
                return new AdLoader(context, this.b.a(), pj3.zza);
            } catch (RemoteException e) {
                li3.d("Failed to build AdLoader.", e);
                return new AdLoader(context, new na3(new qa3()), pj3.zza);
            }
        }

        public Builder forAdManagerAdView(OnAdManagerAdViewLoadedListener onAdManagerAdViewLoadedListener, AdSize... adSizeArr) {
            if (adSizeArr == null || adSizeArr.length <= 0) {
                jj1.h("The supported ad sizes must contain at least one valid ad size.");
                return null;
            }
            try {
                this.b.O0(new tr2(onAdManagerAdViewLoadedListener), new hk3(this.a, adSizeArr));
                return this;
            } catch (RemoteException e) {
                li3.f("Failed to add Google Ad Manager banner ad listener", e);
                return this;
            }
        }

        public Builder forNativeAd(NativeAd.OnNativeAdLoadedListener onNativeAdLoadedListener) {
            try {
                this.b.n(new zw2(onNativeAdLoadedListener));
                return this;
            } catch (RemoteException e) {
                li3.f("Failed to add google native ad listener", e);
                return this;
            }
        }

        public Builder withAdListener(AdListener adListener) {
            try {
                this.b.g0(new ac3(adListener));
                return this;
            } catch (RemoteException e) {
                li3.f("Failed to set AdListener.", e);
                return this;
            }
        }

        public Builder withAdManagerAdViewOptions(AdManagerAdViewOptions adManagerAdViewOptions) {
            try {
                this.b.a1(adManagerAdViewOptions);
                return this;
            } catch (RemoteException e) {
                li3.f("Failed to specify Ad Manager banner ad options", e);
                return this;
            }
        }

        public Builder withNativeAdOptions(NativeAdOptions nativeAdOptions) {
            try {
                this.b.u0(new ht2(4, nativeAdOptions.shouldReturnUrlsForImageAssets(), -1, nativeAdOptions.shouldRequestMultipleImages(), nativeAdOptions.getAdChoicesPlacement(), nativeAdOptions.getVideoOptions() != null ? new tb3(nativeAdOptions.getVideoOptions()) : null, nativeAdOptions.zzc(), nativeAdOptions.getMediaAspectRatio(), nativeAdOptions.zza(), nativeAdOptions.zzb(), nativeAdOptions.zzd() - 1));
                return this;
            } catch (RemoteException e) {
                li3.f("Failed to specify native ad options", e);
                return this;
            }
        }

        @Deprecated
        public final Builder zzc(com.google.android.gms.ads.formats.NativeAdOptions nativeAdOptions) {
            try {
                this.b.u0(new ht2(4, nativeAdOptions.shouldReturnUrlsForImageAssets(), nativeAdOptions.getImageOrientation(), nativeAdOptions.shouldRequestMultipleImages(), nativeAdOptions.getAdChoicesPlacement(), nativeAdOptions.getVideoOptions() != null ? new tb3(nativeAdOptions.getVideoOptions()) : null, nativeAdOptions.zza(), nativeAdOptions.getMediaAspectRatio(), 0, false, 0));
                return this;
            } catch (RemoteException e) {
                li3.f("Failed to specify native ad options", e);
                return this;
            }
        }
    }

    public AdLoader(Context context, jw2 jw2Var, pj3 pj3Var) {
        this.b = context;
        this.c = jw2Var;
        this.a = pj3Var;
    }

    public final void a(final j83 j83Var) {
        Context context = this.b;
        ns2.a(context);
        if (((Boolean) xs2.zzc.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzld)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: kl2
                    @Override // java.lang.Runnable
                    public final void run() {
                        AdLoader adLoader = this.zza;
                        j83 j83Var2 = j83Var;
                        try {
                            jw2 jw2Var = adLoader.c;
                            pj3 pj3Var = adLoader.a;
                            Context context2 = adLoader.b;
                            pj3Var.getClass();
                            jw2Var.U0(pj3.a(context2, j83Var2));
                        } catch (RemoteException e) {
                            li3.d("Failed to load ad.", e);
                        }
                    }
                });
                return;
            }
        }
        try {
            jw2 jw2Var = this.c;
            this.a.getClass();
            jw2Var.U0(pj3.a(context, j83Var));
        } catch (RemoteException e) {
            li3.d("Failed to load ad.", e);
        }
    }

    public boolean isLoading() {
        try {
            return this.c.c();
        } catch (RemoteException e) {
            li3.f("Failed to check if ad is loading.", e);
            return false;
        }
    }

    public void loadAd(AdRequest adRequest) {
        a(adRequest.zza);
    }

    public void loadAds(AdRequest adRequest, int i) {
        j83 j83Var = adRequest.zza;
        try {
            jw2 jw2Var = this.c;
            pj3 pj3Var = this.a;
            Context context = this.b;
            pj3Var.getClass();
            jw2Var.G(pj3.a(context, j83Var), i);
        } catch (RemoteException e) {
            li3.d("Failed to load ads.", e);
        }
    }

    public void loadAd(AdManagerAdRequest adManagerAdRequest) {
        a(adManagerAdRequest.zza);
    }
}
