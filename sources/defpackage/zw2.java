package defpackage;

import com.google.android.gms.ads.nativead.NativeAd;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class zw2 extends au2 {
    public final NativeAd.OnNativeAdLoadedListener a;

    public zw2(NativeAd.OnNativeAdLoadedListener onNativeAdLoadedListener) {
        this.a = onNativeAdLoadedListener;
    }

    @Override // defpackage.au2
    public final void h1(bu2 bu2Var) {
        this.a.onNativeAdLoaded(new yw2(bu2Var));
    }
}
