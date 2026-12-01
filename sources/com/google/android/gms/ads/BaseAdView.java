package com.google.android.gms.ads;

import android.content.Context;
import android.os.RemoteException;
import android.util.AttributeSet;
import android.view.View;
import android.view.ViewGroup;
import com.google.android.gms.ads.admanager.AppEventListener;
import defpackage.e03;
import defpackage.hk3;
import defpackage.li3;
import defpackage.my1;
import defpackage.ns2;
import defpackage.pj3;
import defpackage.q83;
import defpackage.rs2;
import defpackage.tr2;
import defpackage.u83;
import defpackage.ur2;
import defpackage.vx2;
import defpackage.xs2;
import defpackage.y63;
import defpackage.yr2;
import defpackage.yy2;
import org.checkerframework.checker.initialization.qual.NotOnlyInitialized;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public abstract class BaseAdView extends ViewGroup {

    @NotOnlyInitialized
    protected final u83 zza;

    public BaseAdView(Context context, int i) {
        super(context);
        this.zza = new u83(this, null, false, pj3.zza, i);
    }

    public void destroy() {
        ns2.a(getContext());
        if (((Boolean) xs2.zze.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzla)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: com.google.android.gms.ads.b
                    @Override // java.lang.Runnable
                    public final void run() {
                        BaseAdView baseAdView = this.zza;
                        try {
                            u83 u83Var = baseAdView.zza;
                            u83Var.getClass();
                            try {
                                yy2 yy2Var = u83Var.j;
                                if (yy2Var != null) {
                                    yy2Var.W();
                                    return;
                                }
                                return;
                            } catch (RemoteException e) {
                                li3.g("#007 Could not call remote method.", e);
                                return;
                            }
                        } catch (IllegalStateException e2) {
                            vx2.a(baseAdView.getContext()).e("BaseAdView.destroy", e2);
                        }
                        vx2.a(baseAdView.getContext()).e("BaseAdView.destroy", e2);
                    }
                });
                return;
            }
        }
        u83 u83Var = this.zza;
        u83Var.getClass();
        try {
            yy2 yy2Var = u83Var.j;
            if (yy2Var != null) {
                yy2Var.W();
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    public AdListener getAdListener() {
        return this.zza.g;
    }

    public AdSize getAdSize() {
        hk3 hk3VarE;
        u83 u83Var = this.zza;
        u83Var.getClass();
        try {
            yy2 yy2Var = u83Var.j;
            if (yy2Var != null && (hk3VarE = yy2Var.e()) != null) {
                return new AdSize(hk3VarE.zze, hk3VarE.zzb, hk3VarE.zza);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
        AdSize[] adSizeArr = u83Var.h;
        if (adSizeArr != null) {
            return adSizeArr[0];
        }
        return null;
    }

    public String getAdUnitId() {
        yy2 yy2Var;
        u83 u83Var = this.zza;
        if (u83Var.l == null && (yy2Var = u83Var.j) != null) {
            try {
                u83Var.l = yy2Var.F();
            } catch (RemoteException e) {
                li3.g("#007 Could not call remote method.", e);
            }
        }
        return u83Var.l;
    }

    public OnPaidEventListener getOnPaidEventListener() {
        return this.zza.p;
    }

    public ResponseInfo getResponseInfo() {
        y63 y63VarF;
        u83 u83Var = this.zza;
        u83Var.getClass();
        try {
            yy2 yy2Var = u83Var.j;
            y63VarF = yy2Var != null ? yy2Var.f() : null;
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
        if (y63VarF != null) {
            return new ResponseInfo(y63VarF);
        }
        return null;
    }

    public boolean isCollapsible() {
        u83 u83Var = this.zza;
        u83Var.getClass();
        try {
            yy2 yy2Var = u83Var.j;
            if (yy2Var != null) {
                return yy2Var.P0();
            }
            return false;
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            return false;
        }
    }

    public boolean isLoading() {
        u83 u83Var = this.zza;
        u83Var.getClass();
        try {
            yy2 yy2Var = u83Var.j;
            if (yy2Var != null) {
                return yy2Var.W0();
            }
            return false;
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
            return false;
        }
    }

    public void loadAd(final AdRequest adRequest) {
        e03.e("#008 Must be called on the main UI thread.");
        ns2.a(getContext());
        if (((Boolean) xs2.zzf.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzld)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: com.google.android.gms.ads.d
                    @Override // java.lang.Runnable
                    public final void run() {
                        BaseAdView baseAdView = this.zza;
                        try {
                            baseAdView.zza.b(adRequest.zza);
                        } catch (IllegalStateException e) {
                            vx2.a(baseAdView.getContext()).e("BaseAdView.loadAd", e);
                        }
                    }
                });
                return;
            }
        }
        this.zza.b(adRequest.zza);
    }

    @Override // android.view.ViewGroup, android.view.View
    public void onLayout(boolean z, int i, int i2, int i3, int i4) {
        View childAt = getChildAt(0);
        if (childAt == null || childAt.getVisibility() == 8) {
            return;
        }
        int measuredWidth = childAt.getMeasuredWidth();
        int measuredHeight = childAt.getMeasuredHeight();
        int i5 = ((i3 - i) - measuredWidth) / 2;
        int i6 = ((i4 - i2) - measuredHeight) / 2;
        childAt.layout(i5, i6, measuredWidth + i5, measuredHeight + i6);
    }

    @Override // android.view.View
    public final void onMeasure(int i, int i2) {
        AdSize adSize;
        int heightInPixels;
        int measuredWidth = 0;
        View childAt = getChildAt(0);
        if (childAt == null || childAt.getVisibility() == 8) {
            try {
                adSize = getAdSize();
            } catch (NullPointerException e) {
                li3.d("Unable to retrieve ad size.", e);
                adSize = null;
            }
            if (adSize != null) {
                Context context = getContext();
                int widthInPixels = adSize.getWidthInPixels(context);
                heightInPixels = adSize.getHeightInPixels(context);
                measuredWidth = widthInPixels;
            } else {
                heightInPixels = 0;
            }
        } else {
            measureChild(childAt, i, i2);
            measuredWidth = childAt.getMeasuredWidth();
            heightInPixels = childAt.getMeasuredHeight();
        }
        setMeasuredDimension(View.resolveSize(Math.max(measuredWidth, getSuggestedMinimumWidth()), i), View.resolveSize(Math.max(heightInPixels, getSuggestedMinimumHeight()), i2));
    }

    public void pause() {
        ns2.a(getContext());
        if (((Boolean) xs2.zzg.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzlb)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: com.google.android.gms.ads.c
                    @Override // java.lang.Runnable
                    public final void run() {
                        BaseAdView baseAdView = this.zza;
                        try {
                            u83 u83Var = baseAdView.zza;
                            u83Var.getClass();
                            try {
                                yy2 yy2Var = u83Var.j;
                                if (yy2Var != null) {
                                    yy2Var.z();
                                    return;
                                }
                                return;
                            } catch (RemoteException e) {
                                li3.g("#007 Could not call remote method.", e);
                                return;
                            }
                        } catch (IllegalStateException e2) {
                            vx2.a(baseAdView.getContext()).e("BaseAdView.pause", e2);
                        }
                        vx2.a(baseAdView.getContext()).e("BaseAdView.pause", e2);
                    }
                });
                return;
            }
        }
        u83 u83Var = this.zza;
        u83Var.getClass();
        try {
            yy2 yy2Var = u83Var.j;
            if (yy2Var != null) {
                yy2Var.z();
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    public void resume() {
        ns2.a(getContext());
        if (((Boolean) xs2.zzh.b()).booleanValue()) {
            if (((Boolean) rs2.d.c.a(ns2.zzkZ)).booleanValue()) {
                ur2.zzb.execute(new Runnable() { // from class: com.google.android.gms.ads.a
                    @Override // java.lang.Runnable
                    public final void run() {
                        BaseAdView baseAdView = this.zza;
                        try {
                            u83 u83Var = baseAdView.zza;
                            u83Var.getClass();
                            try {
                                yy2 yy2Var = u83Var.j;
                                if (yy2Var != null) {
                                    yy2Var.q0();
                                    return;
                                }
                                return;
                            } catch (RemoteException e) {
                                li3.g("#007 Could not call remote method.", e);
                                return;
                            }
                        } catch (IllegalStateException e2) {
                            vx2.a(baseAdView.getContext()).e("BaseAdView.resume", e2);
                        }
                        vx2.a(baseAdView.getContext()).e("BaseAdView.resume", e2);
                    }
                });
                return;
            }
        }
        u83 u83Var = this.zza;
        u83Var.getClass();
        try {
            yy2 yy2Var = u83Var.j;
            if (yy2Var != null) {
                yy2Var.q0();
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    /* JADX WARN: Multi-variable type inference failed */
    public void setAdListener(AdListener adListener) {
        u83 u83Var = this.zza;
        u83Var.g = adListener;
        q83 q83Var = u83Var.e;
        synchronized (q83Var.a) {
            q83Var.b = adListener;
        }
        if (adListener == 0) {
            this.zza.c(null);
            return;
        }
        if (adListener instanceof yr2) {
            this.zza.c((yr2) adListener);
        }
        if (adListener instanceof AppEventListener) {
            this.zza.e((AppEventListener) adListener);
        }
    }

    public void setAdSize(AdSize adSize) {
        AdSize[] adSizeArr = {adSize};
        u83 u83Var = this.zza;
        if (u83Var.h == null) {
            u83Var.d(adSizeArr);
        } else {
            my1.k("The ad size can only be set once on AdView.");
        }
    }

    public void setAdUnitId(String str) {
        u83 u83Var = this.zza;
        if (u83Var.l == null) {
            u83Var.l = str;
        } else {
            my1.k("The ad unit ID can only be set once on AdView.");
        }
    }

    public void setOnPaidEventListener(OnPaidEventListener onPaidEventListener) {
        u83 u83Var = this.zza;
        u83Var.getClass();
        try {
            u83Var.p = onPaidEventListener;
            yy2 yy2Var = u83Var.j;
            if (yy2Var != null) {
                yy2Var.S(new tr2(onPaidEventListener));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    public BaseAdView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet);
        this.zza = new u83(this, attributeSet, false, i);
    }

    public BaseAdView(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i);
        this.zza = new u83(this, attributeSet, false, i2);
    }

    public BaseAdView(Context context, AttributeSet attributeSet, int i, int i2, boolean z) {
        super(context, attributeSet, i);
        this.zza = new u83(this, attributeSet, z, i2);
    }

    public BaseAdView(Context context, AttributeSet attributeSet, boolean z) {
        super(context, attributeSet);
        this.zza = new u83(this, attributeSet, z, pj3.zza, 0);
    }
}
