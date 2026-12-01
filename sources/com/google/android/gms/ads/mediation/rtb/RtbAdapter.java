package com.google.android.gms.ads.mediation.rtb;

import android.os.RemoteException;
import defpackage.az0;
import defpackage.dz0;
import defpackage.ez0;
import defpackage.hz0;
import defpackage.jz0;
import defpackage.lz0;
import defpackage.nv1;
import defpackage.sn1;
import defpackage.v3;
import javax.annotation.ParametersAreNonnullByDefault;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
@ParametersAreNonnullByDefault
public abstract class RtbAdapter extends v3 {
    public abstract void collectSignals(sn1 sn1Var, nv1 nv1Var);

    public void loadRtbAppOpenAd(dz0 dz0Var, az0 az0Var) {
        loadAppOpenAd(dz0Var, az0Var);
    }

    public void loadRtbBannerAd(ez0 ez0Var, az0 az0Var) {
        loadBannerAd(ez0Var, az0Var);
    }

    public void loadRtbInterstitialAd(hz0 hz0Var, az0 az0Var) {
        loadInterstitialAd(hz0Var, az0Var);
    }

    @Deprecated
    public void loadRtbNativeAd(jz0 jz0Var, az0 az0Var) {
        loadNativeAd(jz0Var, az0Var);
    }

    public void loadRtbNativeAdMapper(jz0 jz0Var, az0 az0Var) throws RemoteException {
        loadNativeAdMapper(jz0Var, az0Var);
    }

    public void loadRtbRewardedAd(lz0 lz0Var, az0 az0Var) {
        loadRewardedAd(lz0Var, az0Var);
    }

    public void loadRtbRewardedInterstitialAd(lz0 lz0Var, az0 az0Var) {
        loadRewardedInterstitialAd(lz0Var, az0Var);
    }
}
