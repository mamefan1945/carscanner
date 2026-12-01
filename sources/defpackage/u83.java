package defpackage;

import android.content.Context;
import android.content.res.TypedArray;
import android.os.RemoteException;
import android.text.TextUtils;
import android.util.AttributeSet;
import android.view.View;
import com.google.android.gms.ads.AdListener;
import com.google.android.gms.ads.AdSize;
import com.google.android.gms.ads.BaseAdView;
import com.google.android.gms.ads.OnPaidEventListener;
import com.google.android.gms.ads.VideoController;
import com.google.android.gms.ads.VideoOptions;
import com.google.android.gms.ads.admanager.AppEventListener;
import com.google.android.gms.dynamic.IObjectWrapper;
import java.util.concurrent.atomic.AtomicBoolean;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class u83 {
    public final nv2 a;
    public final pj3 b;
    public final AtomicBoolean c;
    public final VideoController d;
    public final q83 e;
    public yr2 f;
    public AdListener g;
    public AdSize[] h;
    public AppEventListener i;
    public yy2 j;
    public VideoOptions k;
    public String l;
    public final BaseAdView m;
    public final int n;
    public boolean o;
    public OnPaidEventListener p;

    public u83(BaseAdView baseAdView, AttributeSet attributeSet, boolean z, pj3 pj3Var, int i) {
        AdSize[] adSizeArrA;
        hk3 hk3Var;
        this.a = new nv2();
        this.d = new VideoController();
        this.e = new q83(this);
        this.m = baseAdView;
        this.b = pj3Var;
        this.j = null;
        this.c = new AtomicBoolean(false);
        this.n = i;
        if (attributeSet != null) {
            Context context = baseAdView.getContext();
            try {
                TypedArray typedArrayObtainAttributes = context.getResources().obtainAttributes(attributeSet, bi1.AdsAttrs);
                String string = typedArrayObtainAttributes.getString(bi1.AdsAttrs_adSize);
                String string2 = typedArrayObtainAttributes.getString(bi1.AdsAttrs_adSizes);
                boolean zIsEmpty = TextUtils.isEmpty(string);
                boolean zIsEmpty2 = TextUtils.isEmpty(string2);
                if (!zIsEmpty && zIsEmpty2) {
                    adSizeArrA = im0.A(string);
                } else {
                    if (!zIsEmpty || zIsEmpty2) {
                        if (zIsEmpty) {
                            typedArrayObtainAttributes.recycle();
                            throw new IllegalArgumentException("Required XML attribute \"adSize\" was missing.");
                        }
                        typedArrayObtainAttributes.recycle();
                        throw new IllegalArgumentException("Either XML attribute \"adSize\" or XML attribute \"supportedAdSizes\" should be specified, but not both.");
                    }
                    adSizeArrA = im0.A(string2);
                }
                String string3 = typedArrayObtainAttributes.getString(bi1.AdsAttrs_adUnitId);
                typedArrayObtainAttributes.recycle();
                if (TextUtils.isEmpty(string3)) {
                    throw new IllegalArgumentException("Required XML attribute \"adUnitId\" was missing.");
                }
                if (!z && adSizeArrA.length != 1) {
                    throw new IllegalArgumentException("The adSizes XML attribute is only allowed on PublisherAdViews.");
                }
                this.h = adSizeArrA;
                this.l = string3;
                if (baseAdView.isInEditMode()) {
                    ea3 ea3Var = is2.e.a;
                    AdSize adSize = this.h[0];
                    if (adSize.equals(AdSize.INVALID)) {
                        hk3Var = new hk3("invalid", 0, 0, false, 0, 0, null, false, false, false, true, false, false, false, false);
                    } else {
                        hk3Var = new hk3(context, adSize);
                        hk3Var.zzj = i == 1;
                    }
                    ea3Var.getClass();
                    ea3.e(baseAdView, hk3Var, "Ads by Google", -16777216, -1);
                }
            } catch (IllegalArgumentException e) {
                ea3 ea3Var2 = is2.e.a;
                hk3 hk3Var2 = new hk3(context, AdSize.BANNER);
                String message = e.getMessage();
                String message2 = e.getMessage();
                ea3Var2.getClass();
                if (message2 != null) {
                    li3.e(message2);
                }
                ea3.e(baseAdView, hk3Var2, message, oz1.CATEGORY_MASK, -16777216);
            }
        }
    }

    public static hk3 a(Context context, AdSize[] adSizeArr, int i) {
        for (AdSize adSize : adSizeArr) {
            if (adSize.equals(AdSize.INVALID)) {
                return new hk3("invalid", 0, 0, false, 0, 0, null, false, false, false, true, false, false, false, false);
            }
        }
        hk3 hk3Var = new hk3(context, adSizeArr);
        hk3Var.zzj = i == 1;
        return hk3Var;
    }

    /* JADX WARN: Code duplicated, block: B:37:0x00d5 A[Catch: RemoteException -> 0x00d3, TRY_LEAVE, TryCatch #0 {RemoteException -> 0x00d3, blocks: (B:28:0x00a2, B:30:0x00a8, B:32:0x00b6, B:34:0x00c8, B:37:0x00d5), top: B:51:0x00a2, outer: #1 }] */
    public final void b(j83 j83Var) {
        try {
            long jCurrentTimeMillis = System.currentTimeMillis();
            yy2 yy2Var = this.j;
            BaseAdView baseAdView = this.m;
            if (yy2Var == null) {
                if (this.h == null || this.l == null) {
                    throw new IllegalStateException("The ad size and ad unit ID must be set before loadAd is called.");
                }
                Context context = baseAdView.getContext();
                hk3 hk3VarA = a(context, this.h, this.n);
                yy2 yy2Var2 = "search_v2".equals(hk3VarA.zza) ? (yy2) new uo2(is2.e.b, context, hk3VarA, this.l).d(context, false) : (yy2) new ho2(is2.e.b, context, hk3VarA, this.l, this.a).d(context, false);
                this.j = yy2Var2;
                yy2Var2.D(new ac3(this.e));
                yr2 yr2Var = this.f;
                if (yr2Var != null) {
                    this.j.Y0(new tr2(yr2Var));
                }
                AppEventListener appEventListener = this.i;
                if (appEventListener != null) {
                    this.j.i0(new tq2(appEventListener));
                }
                VideoOptions videoOptions = this.k;
                if (videoOptions != null) {
                    this.j.B(new tb3(videoOptions));
                }
                this.j.S(new tr2(this.p));
                this.j.b1(this.o);
                yy2 yy2Var3 = this.j;
                if (yy2Var3 != null) {
                    try {
                        final IObjectWrapper iObjectWrapperJ = yy2Var3.J();
                        if (iObjectWrapperJ != null) {
                            if (((Boolean) xs2.zzf.b()).booleanValue()) {
                                if (((Boolean) rs2.d.c.a(ns2.zzld)).booleanValue()) {
                                    ea3.zza.post(new Runnable() { // from class: m83
                                        @Override // java.lang.Runnable
                                        public final void run() {
                                            u83 u83Var = this.zza;
                                            u83Var.m.addView((View) m81.l1(iObjectWrapperJ));
                                        }
                                    });
                                } else {
                                    baseAdView.addView((View) m81.l1(iObjectWrapperJ));
                                }
                            } else {
                                baseAdView.addView((View) m81.l1(iObjectWrapperJ));
                            }
                        }
                    } catch (RemoteException e) {
                        li3.g("#007 Could not call remote method.", e);
                    }
                }
            }
            j83Var.m = jCurrentTimeMillis;
            yy2 yy2Var4 = this.j;
            if (yy2Var4 == null) {
                throw null;
            }
            pj3 pj3Var = this.b;
            Context context2 = baseAdView.getContext();
            pj3Var.getClass();
            yy2Var4.k(pj3.a(context2, j83Var));
        } catch (RemoteException e2) {
            li3.g("#007 Could not call remote method.", e2);
        }
    }

    public final void c(yr2 yr2Var) {
        try {
            this.f = yr2Var;
            yy2 yy2Var = this.j;
            if (yy2Var != null) {
                yy2Var.Y0(yr2Var != null ? new tr2(yr2Var) : null);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    public final void d(AdSize... adSizeArr) {
        BaseAdView baseAdView = this.m;
        this.h = adSizeArr;
        try {
            yy2 yy2Var = this.j;
            if (yy2Var != null) {
                yy2Var.C0(a(baseAdView.getContext(), this.h, this.n));
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
        baseAdView.requestLayout();
    }

    public final void e(AppEventListener appEventListener) {
        try {
            this.i = appEventListener;
            yy2 yy2Var = this.j;
            if (yy2Var != null) {
                yy2Var.i0(appEventListener != null ? new tq2(appEventListener) : null);
            }
        } catch (RemoteException e) {
            li3.g("#007 Could not call remote method.", e);
        }
    }

    public u83(BaseAdView baseAdView, AttributeSet attributeSet, boolean z, int i) {
        this(baseAdView, attributeSet, z, pj3.zza, i);
    }
}
