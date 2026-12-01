package com.google.android.material.elevation;

import android.content.Context;
import android.graphics.Color;
import android.view.View;
import android.view.ViewParent;
import androidx.core.graphics.ColorUtils;
import androidx.core.view.ViewCompat;
import defpackage.bw0;
import defpackage.ix0;
import defpackage.nf1;
import defpackage.p11;
import defpackage.qf;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public class ElevationOverlayProvider {
    public static final int f = (int) Math.round(5.1000000000000005d);
    public final boolean a;
    public final int b;
    public final int c;
    public final int d;
    public final float e;

    public ElevationOverlayProvider(Context context) {
        this(bw0.b(context, nf1.elevationOverlayEnabled, false), ix0.c(context, nf1.elevationOverlayColor, 0), ix0.c(context, nf1.elevationOverlayAccentColor, 0), ix0.c(context, nf1.colorSurface, 0), context.getResources().getDisplayMetrics().density);
    }

    public int calculateOverlayAlpha(float f2) {
        return Math.round(calculateOverlayAlphaFraction(f2) * 255.0f);
    }

    public float calculateOverlayAlphaFraction(float f2) {
        float f3 = this.e;
        return (f3 <= qf.HUE_RED || f2 <= qf.HUE_RED) ? qf.HUE_RED : Math.min(((((float) Math.log1p(f2 / f3)) * 4.5f) + 2.0f) / 100.0f, 1.0f);
    }

    public int compositeOverlay(int i, float f2) {
        int i2;
        float fCalculateOverlayAlphaFraction = calculateOverlayAlphaFraction(f2);
        int iAlpha = Color.alpha(i);
        int iF = ix0.f(fCalculateOverlayAlphaFraction, ColorUtils.setAlphaComponent(i, p11.ACTION_MASK), this.b);
        if (fCalculateOverlayAlphaFraction > qf.HUE_RED && (i2 = this.c) != 0) {
            iF = ColorUtils.compositeColors(ColorUtils.setAlphaComponent(i2, f), iF);
        }
        return ColorUtils.setAlphaComponent(iF, iAlpha);
    }

    public int compositeOverlayIfNeeded(int i, float f2) {
        return (this.a && ColorUtils.setAlphaComponent(i, p11.ACTION_MASK) == this.d) ? compositeOverlay(i, f2) : i;
    }

    public int compositeOverlayWithThemeSurfaceColorIfNeeded(float f2, View view) {
        return compositeOverlayWithThemeSurfaceColorIfNeeded(getParentAbsoluteElevation(view) + f2);
    }

    public float getParentAbsoluteElevation(View view) {
        float elevation = qf.HUE_RED;
        for (ViewParent parent = view.getParent(); parent instanceof View; parent = parent.getParent()) {
            elevation += ViewCompat.getElevation((View) parent);
        }
        return elevation;
    }

    public int getThemeElevationOverlayColor() {
        return this.b;
    }

    public int getThemeSurfaceColor() {
        return this.d;
    }

    public boolean isThemeElevationOverlayEnabled() {
        return this.a;
    }

    public int compositeOverlayWithThemeSurfaceColorIfNeeded(float f2) {
        return compositeOverlayIfNeeded(this.d, f2);
    }

    public int compositeOverlayIfNeeded(int i, float f2, View view) {
        return compositeOverlayIfNeeded(i, getParentAbsoluteElevation(view) + f2);
    }

    public ElevationOverlayProvider(boolean z, int i, int i2, int i3, float f2) {
        this.a = z;
        this.b = i;
        this.c = i2;
        this.d = i3;
        this.e = f2;
    }

    public int compositeOverlay(int i, float f2, View view) {
        return compositeOverlay(i, getParentAbsoluteElevation(view) + f2);
    }
}
