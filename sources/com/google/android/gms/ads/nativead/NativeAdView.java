package com.google.android.gms.ads.nativead;

import android.content.Context;
import android.os.RemoteException;
import android.util.AttributeSet;
import android.view.MotionEvent;
import android.view.View;
import android.view.ViewGroup;
import android.widget.FrameLayout;
import com.google.android.gms.dynamic.IObjectWrapper;
import defpackage.hq2;
import defpackage.is2;
import defpackage.li3;
import defpackage.m81;
import defpackage.ns2;
import defpackage.rs2;
import defpackage.rt2;
import defpackage.uz2;
import defpackage.vr2;
import defpackage.xq2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class NativeAdView extends FrameLayout {
    public final FrameLayout a;
    public final rt2 b;

    public NativeAdView(Context context) {
        super(context);
        this.a = a(context);
        this.b = b();
    }

    public final FrameLayout a(Context context) {
        FrameLayout frameLayout = new FrameLayout(context);
        frameLayout.setLayoutParams(new FrameLayout.LayoutParams(-1, -1));
        addView(frameLayout);
        return frameLayout;
    }

    @Override // android.view.ViewGroup
    public final void addView(View view, int i, ViewGroup.LayoutParams layoutParams) {
        super.addView(view, i, layoutParams);
        super.bringChildToFront(this.a);
    }

    public final rt2 b() {
        if (isInEditMode()) {
            return null;
        }
        xq2 xq2Var = is2.e.b;
        FrameLayout frameLayout = this.a;
        Context context = frameLayout.getContext();
        xq2Var.getClass();
        return (rt2) new hq2(xq2Var, this, frameLayout, context).d(context, false);
    }

    @Override // android.view.ViewGroup, android.view.ViewParent
    public final void bringChildToFront(View view) {
        super.bringChildToFront(view);
        FrameLayout frameLayout = this.a;
        if (frameLayout != view) {
            super.bringChildToFront(frameLayout);
        }
    }

    public final void c(View view, String str) {
        rt2 rt2Var = this.b;
        if (rt2Var == null) {
            return;
        }
        try {
            rt2Var.Y(new m81(view), str);
        } catch (RemoteException e) {
            li3.d("Unable to call setAssetView on delegate", e);
        }
    }

    public void destroy() {
        rt2 rt2Var = this.b;
        if (rt2Var == null) {
            return;
        }
        try {
            rt2Var.b();
        } catch (RemoteException e) {
            li3.d("Unable to destroy native ad view", e);
        }
    }

    @Override // android.view.ViewGroup, android.view.View
    public final boolean dispatchTouchEvent(MotionEvent motionEvent) {
        rt2 rt2Var = this.b;
        if (rt2Var != null) {
            if (((Boolean) rs2.d.c.a(ns2.zzlv)).booleanValue()) {
                try {
                    rt2Var.f1(new m81(motionEvent));
                } catch (RemoteException e) {
                    li3.d("Unable to call handleTouchEvent on delegate", e);
                }
            }
        }
        return super.dispatchTouchEvent(motionEvent);
    }

    public AdChoicesView getAdChoicesView() {
        View viewZza = zza("3011");
        if (viewZza instanceof AdChoicesView) {
            return (AdChoicesView) viewZza;
        }
        return null;
    }

    public final View getAdvertiserView() {
        return zza("3005");
    }

    public final View getBodyView() {
        return zza("3004");
    }

    public final View getCallToActionView() {
        return zza("3002");
    }

    public final View getHeadlineView() {
        return zza("3001");
    }

    public final View getIconView() {
        return zza("3003");
    }

    public final View getImageView() {
        return zza("3008");
    }

    public final MediaView getMediaView() {
        View viewZza = zza("3010");
        if (viewZza instanceof MediaView) {
            return (MediaView) viewZza;
        }
        if (viewZza == null) {
            return null;
        }
        li3.b("View is not an instance of MediaView");
        return null;
    }

    public final View getPriceView() {
        return zza("3007");
    }

    public final View getStarRatingView() {
        return zza("3009");
    }

    public final View getStoreView() {
        return zza("3006");
    }

    @Override // android.view.View
    public final void onVisibilityChanged(View view, int i) {
        super.onVisibilityChanged(view, i);
        rt2 rt2Var = this.b;
        if (rt2Var == null) {
            return;
        }
        try {
            rt2Var.f0(new m81(view), i);
        } catch (RemoteException e) {
            li3.d("Unable to call onVisibilityChanged on delegate", e);
        }
    }

    @Override // android.view.ViewGroup
    public final void removeAllViews() {
        super.removeAllViews();
        addView(this.a);
    }

    @Override // android.view.ViewGroup, android.view.ViewManager
    public final void removeView(View view) {
        if (this.a == view) {
            return;
        }
        super.removeView(view);
    }

    public void setAdChoicesView(AdChoicesView adChoicesView) {
        c(adChoicesView, "3011");
    }

    public final void setAdvertiserView(View view) {
        c(view, "3005");
    }

    public final void setBodyView(View view) {
        c(view, "3004");
    }

    public final void setCallToActionView(View view) {
        c(view, "3002");
    }

    public final void setClickConfirmingView(View view) {
        rt2 rt2Var = this.b;
        if (rt2Var == null) {
            return;
        }
        try {
            rt2Var.K0(new m81(view));
        } catch (RemoteException e) {
            li3.d("Unable to call setClickConfirmingView on delegate", e);
        }
    }

    public final void setHeadlineView(View view) {
        c(view, "3001");
    }

    public final void setIconView(View view) {
        c(view, "3003");
    }

    public final void setImageView(View view) {
        c(view, "3008");
    }

    public final void setMediaView(MediaView mediaView) {
        rt2 rt2Var;
        c(mediaView, "3010");
        if (mediaView == null) {
            return;
        }
        vr2 vr2Var = new vr2(this);
        synchronized (mediaView) {
            mediaView.d = vr2Var;
            if (mediaView.a && (rt2Var = vr2Var.zza.b) != null) {
                try {
                    rt2Var.x0();
                } catch (RemoteException e) {
                    li3.d("Unable to call setMediaContent on delegate", e);
                }
            }
        }
        mediaView.a(new uz2(this));
    }

    public void setNativeAd(NativeAd nativeAd) {
        rt2 rt2Var = this.b;
        if (rt2Var == null) {
            return;
        }
        try {
            rt2Var.Z((IObjectWrapper) nativeAd.zza());
        } catch (RemoteException e) {
            li3.d("Unable to call setNativeAd on delegate", e);
        }
    }

    public final void setPriceView(View view) {
        c(view, "3007");
    }

    public final void setStarRatingView(View view) {
        c(view, "3009");
    }

    public final void setStoreView(View view) {
        c(view, "3006");
    }

    public final View zza(String str) {
        rt2 rt2Var = this.b;
        if (rt2Var != null) {
            try {
                IObjectWrapper iObjectWrapperA = rt2Var.A(str);
                if (iObjectWrapperA != null) {
                    return (View) m81.l1(iObjectWrapperA);
                }
            } catch (RemoteException e) {
                li3.d("Unable to call getAssetView on delegate", e);
            }
        }
        return null;
    }

    public NativeAdView(Context context, AttributeSet attributeSet) {
        super(context, attributeSet);
        this.a = a(context);
        this.b = b();
    }

    public NativeAdView(Context context, AttributeSet attributeSet, int i) {
        super(context, attributeSet, i);
        this.a = a(context);
        this.b = b();
    }

    public NativeAdView(Context context, AttributeSet attributeSet, int i, int i2) {
        super(context, attributeSet, i, i2);
        this.a = a(context);
        this.b = b();
    }
}
