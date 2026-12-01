package androidx.core.view;

import android.view.WindowInsetsAnimation;
import android.view.animation.Interpolator;
import defpackage.gf2;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class i extends gf2 {
    public final WindowInsetsAnimation f;

    public i(WindowInsetsAnimation windowInsetsAnimation) {
        super(0, null, 0L);
        this.f = windowInsetsAnimation;
    }

    @Override // defpackage.gf2
    public final float a() {
        return this.f.getAlpha();
    }

    @Override // defpackage.gf2
    public final long b() {
        return this.f.getDurationMillis();
    }

    @Override // defpackage.gf2
    public final float c() {
        return this.f.getFraction();
    }

    @Override // defpackage.gf2
    public final float d() {
        return this.f.getInterpolatedFraction();
    }

    @Override // defpackage.gf2
    public final Interpolator e() {
        return this.f.getInterpolator();
    }

    @Override // defpackage.gf2
    public final int f() {
        return this.f.getTypeMask();
    }

    @Override // defpackage.gf2
    public final void g(float f) {
        this.f.setAlpha(f);
    }

    @Override // defpackage.gf2
    public final void h(float f) {
        this.f.setFraction(f);
    }
}
