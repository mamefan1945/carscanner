package androidx.vectordrawable.graphics.drawable;

import android.content.res.Resources;
import android.graphics.drawable.Drawable;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class c extends Drawable.ConstantState {
    public final Drawable.ConstantState a;

    public c(Drawable.ConstantState constantState) {
        this.a = constantState;
    }

    @Override // android.graphics.drawable.Drawable.ConstantState
    public final boolean canApplyTheme() {
        return this.a.canApplyTheme();
    }

    @Override // android.graphics.drawable.Drawable.ConstantState
    public final int getChangingConfigurations() {
        return this.a.getChangingConfigurations();
    }

    @Override // android.graphics.drawable.Drawable.ConstantState
    public final Drawable newDrawable() {
        AnimatedVectorDrawableCompat animatedVectorDrawableCompat = new AnimatedVectorDrawableCompat();
        Drawable drawableNewDrawable = this.a.newDrawable();
        animatedVectorDrawableCompat.a = drawableNewDrawable;
        drawableNewDrawable.setCallback(animatedVectorDrawableCompat.f);
        return animatedVectorDrawableCompat;
    }

    @Override // android.graphics.drawable.Drawable.ConstantState
    public final Drawable newDrawable(Resources resources) {
        AnimatedVectorDrawableCompat animatedVectorDrawableCompat = new AnimatedVectorDrawableCompat();
        Drawable drawableNewDrawable = this.a.newDrawable(resources);
        animatedVectorDrawableCompat.a = drawableNewDrawable;
        drawableNewDrawable.setCallback(animatedVectorDrawableCompat.f);
        return animatedVectorDrawableCompat;
    }

    @Override // android.graphics.drawable.Drawable.ConstantState
    public final Drawable newDrawable(Resources resources, Resources.Theme theme) {
        AnimatedVectorDrawableCompat animatedVectorDrawableCompat = new AnimatedVectorDrawableCompat();
        Drawable drawableNewDrawable = this.a.newDrawable(resources, theme);
        animatedVectorDrawableCompat.a = drawableNewDrawable;
        drawableNewDrawable.setCallback(animatedVectorDrawableCompat.f);
        return animatedVectorDrawableCompat;
    }
}
