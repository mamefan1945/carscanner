package com.google.android.gms.ads.admanager;

import android.content.Context;
import android.os.RemoteException;
import android.util.AttributeSet;
import android.view.View;
import com.google.android.gms.ads.AdSize;
import com.google.android.gms.ads.BaseAdView;
import com.google.android.gms.ads.VideoController;
import com.google.android.gms.ads.VideoOptions;
import com.google.android.gms.ads.admanager.AdManagerAdView;
import com.google.android.gms.dynamic.IObjectWrapper;
import defpackage.e03;
import defpackage.jj1;
import defpackage.li3;
import defpackage.m81;
import defpackage.ns2;
import defpackage.rs2;
import defpackage.tb3;
import defpackage.u83;
import defpackage.ur2;
import defpackage.vx2;
import defpackage.xs2;
import defpackage.yy2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AdManagerAdView extends BaseAdView {
    public AdManagerAdView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i, 0, true);
        e03.h(context, "Context cannot be null");
    }

    public static /* synthetic */ void a(AdManagerAdView adManagerAdView, AdManagerAdRequest adManagerAdRequest) {
        try {
            adManagerAdView.zza.b(adManagerAdRequest.a());
        } catch (IllegalStateException e) {
            vx2.a(adManagerAdView.getContext()).e("AdManagerAdView.loadAd", e);
        }
    }

    public final boolean b(yy2 yy2Var) {
        u83 u83Var = this.zza;
        u83Var.getClass();
        try {
            IObjectWrapper iObjectWrapperJ = yy2Var.J();
            if (iObjectWrapperJ == null || ((View) m81.l1(iObjectWrapperJ)).getParent() != null) {
                return false;
            }
            u83Var.m.addView((View) m81.l1(iObjectWrapperJ));
            u83Var.j = yy2Var;
            return true;
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            return false;
        }
    }

    public AdSize[] getAdSizes() {
        return this.zza.h;
    }

    public AppEventListener getAppEventListener() {
        return this.zza.i;
    }

    public VideoController getVideoController() {
        return this.zza.d;
    }

    public VideoOptions getVideoOptions() {
        return this.zza.k;
    }

    public void loadAd(final AdManagerAdRequest adManagerAdRequest) {
        e03.e("#008 Must be called on the main UI thread.");
        ns2.a(getContext());
        if (((Boolean) xs2.zzf.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzld)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: sr2
                    @Override // java.lang.Runnable
                    public final void run() {
                        AdManagerAdView.a(this.zza, adManagerAdRequest);
                    }
                });
                return;
            }
        }
        this.zza.b(adManagerAdRequest.a());
    }

    public void recordManualImpression() {
        u83 u83Var = this.zza;
        if (u83Var.c.getAndSet(true)) {
            return;
        }
        try {
            yy2 yy2Var = u83Var.j;
            if (yy2Var != null) {
                yy2Var.c1();
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    public void setAdSizes(AdSize... adSizeArr) {
        if (adSizeArr == null || adSizeArr.length <= 0) {
            jj1.h("The supported ad sizes must contain at least one valid ad size.");
        } else {
            this.zza.d(adSizeArr);
        }
    }

    public void setAppEventListener(AppEventListener appEventListener) {
        this.zza.e(appEventListener);
    }

    public void setManualImpressionsEnabled(boolean z) {
        u83 u83Var = this.zza;
        u83Var.o = z;
        try {
            yy2 yy2Var = u83Var.j;
            if (yy2Var != null) {
                yy2Var.b1(z);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    public void setVideoOptions(VideoOptions videoOptions) {
        u83 u83Var = this.zza;
        u83Var.k = videoOptions;
        try {
            yy2 yy2Var = u83Var.j;
            if (yy2Var != null) {
                yy2Var.B(videoOptions == null ? null : new tb3(videoOptions));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    public AdManagerAdView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet, true);
        e03.h(context, "Context cannot be null");
    }

    public AdManagerAdView(Context context) {
        super(context, 0);
        e03.h(context, "Context cannot be null");
    }
}
