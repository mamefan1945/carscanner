package com.google.android.gms.ads;

import android.content.Context;
import android.util.DisplayMetrics;
import android.util.TypedValue;
import androidx.recyclerview.widget.ItemTouchHelper;
import defpackage.b2;
import defpackage.dx0;
import defpackage.ea3;
import defpackage.is2;
import defpackage.jj1;
import defpackage.li3;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class AdSize {
    public static final int AUTO_HEIGHT = -2;
    public static final int FULL_WIDTH = -1;
    public final int a;
    public final int b;
    public final String c;
    public boolean d;
    public boolean e;
    public int f;
    public boolean g;
    public int h;
    public static final AdSize BANNER = new AdSize(320, 50, "320x50_mb");
    public static final AdSize FULL_BANNER = new AdSize(468, 60, "468x60_as");
    public static final AdSize LARGE_BANNER = new AdSize(320, 100, "320x100_as");
    public static final AdSize LEADERBOARD = new AdSize(728, 90, "728x90_as");
    public static final AdSize MEDIUM_RECTANGLE = new AdSize(dx0.DEFAULT_FADE_ANIM_DURATION, ItemTouchHelper.Callback.DEFAULT_SWIPE_ANIMATION_DURATION, "300x250_as");
    public static final AdSize WIDE_SKYSCRAPER = new AdSize(160, 600, "160x600_as");

    @Deprecated
    public static final AdSize SMART_BANNER = new AdSize(-1, -2, "smart_banner");
    public static final AdSize FLUID = new AdSize(-3, -4, "fluid");
    public static final AdSize INVALID = new AdSize(0, 0, "invalid");
    public static final AdSize zza = new AdSize(50, 50, "50x50_mb");

    static {
        new AdSize(-3, 0, "search_v2");
    }

    public AdSize(int i, int i2, String str) {
        if (i < 0 && i != -1 && i != -3) {
            jj1.h(b2.j(i, "Invalid width for AdSize: "));
            throw null;
        }
        if (i2 < 0 && i2 != -2 && i2 != -4) {
            jj1.h(b2.j(i2, "Invalid height for AdSize: "));
            throw null;
        }
        this.a = i;
        this.b = i2;
        this.c = str;
    }

    public static AdSize getCurrentOrientationAnchoredAdaptiveBannerAdSize(Context context, int i) {
        AdSize adSizeG = ea3.g(context, i, 0);
        adSizeG.d = true;
        return adSizeG;
    }

    public static AdSize getCurrentOrientationInlineAdaptiveBannerAdSize(Context context, int i) {
        int iF = ea3.f(context, 0);
        if (iF == -1) {
            return INVALID;
        }
        AdSize adSize = new AdSize(i, 0);
        adSize.f = iF;
        adSize.e = true;
        return adSize;
    }

    public static AdSize getInlineAdaptiveBannerAdSize(int i, int i2) {
        AdSize adSize = new AdSize(i, 0);
        adSize.f = i2;
        adSize.e = true;
        if (i2 < 32) {
            li3.e("The maximum height set for the inline adaptive ad size was " + i2 + " dp, which is below the minimum recommended value of 32 dp.");
        }
        return adSize;
    }

    public static AdSize getLandscapeAnchoredAdaptiveBannerAdSize(Context context, int i) {
        AdSize adSizeG = ea3.g(context, i, 2);
        adSizeG.d = true;
        return adSizeG;
    }

    public static AdSize getLandscapeInlineAdaptiveBannerAdSize(Context context, int i) {
        int iF = ea3.f(context, 2);
        AdSize adSize = new AdSize(i, 0);
        if (iF == -1) {
            return INVALID;
        }
        adSize.f = iF;
        adSize.e = true;
        return adSize;
    }

    public static AdSize getPortraitAnchoredAdaptiveBannerAdSize(Context context, int i) {
        AdSize adSizeG = ea3.g(context, i, 1);
        adSizeG.d = true;
        return adSizeG;
    }

    public static AdSize getPortraitInlineAdaptiveBannerAdSize(Context context, int i) {
        int iF = ea3.f(context, 1);
        AdSize adSize = new AdSize(i, 0);
        if (iF == -1) {
            return INVALID;
        }
        adSize.f = iF;
        adSize.e = true;
        return adSize;
    }

    public final boolean equals(Object obj) {
        if (obj == null) {
            return false;
        }
        if (obj == this) {
            return true;
        }
        if (!(obj instanceof AdSize)) {
            return false;
        }
        AdSize adSize = (AdSize) obj;
        return this.a == adSize.a && this.b == adSize.b && this.c.equals(adSize.c);
    }

    public int getHeight() {
        return this.b;
    }

    public int getHeightInPixels(Context context) {
        int i;
        int i2 = this.b;
        if (i2 == -4 || i2 == -3) {
            return -1;
        }
        if (i2 != -2) {
            ea3 ea3Var = is2.e.a;
            return (int) TypedValue.applyDimension(1, i2, context.getResources().getDisplayMetrics());
        }
        DisplayMetrics displayMetrics = context.getResources().getDisplayMetrics();
        float f = displayMetrics.heightPixels;
        float f2 = displayMetrics.density;
        int i3 = (int) (f / f2);
        if (i3 <= 400) {
            i = 32;
        } else {
            i = i3 <= 720 ? 50 : 90;
        }
        return (int) (i * f2);
    }

    public int getWidth() {
        return this.a;
    }

    public int getWidthInPixels(Context context) {
        int i = this.a;
        if (i == -3) {
            return -1;
        }
        if (i == -1) {
            return context.getResources().getDisplayMetrics().widthPixels;
        }
        ea3 ea3Var = is2.e.a;
        return (int) TypedValue.applyDimension(1, i, context.getResources().getDisplayMetrics());
    }

    public final int hashCode() {
        return this.c.hashCode();
    }

    public boolean isAutoHeight() {
        return this.b == -2;
    }

    public boolean isFluid() {
        return this.a == -3 && this.b == -4;
    }

    public boolean isFullWidth() {
        return this.a == -1;
    }

    public final String toString() {
        return this.c;
    }

    /* JADX WARN: Illegal instructions before constructor call */
    public AdSize(int i, int i2) {
        String strValueOf;
        if (i == -1) {
            strValueOf = "FULL";
        } else {
            strValueOf = String.valueOf(i);
        }
        this(i, i2, strValueOf + "x" + (i2 == -2 ? "AUTO" : String.valueOf(i2)) + "_as");
    }
}
