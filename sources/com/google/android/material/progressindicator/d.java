package com.google.android.material.progressindicator;

import android.animation.ObjectAnimator;
import android.content.Context;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Rect;
import androidx.core.graphics.drawable.DrawableCompat;
import androidx.vectordrawable.graphics.drawable.VectorDrawableCompat;
import defpackage.bs0;
import defpackage.e10;
import defpackage.f10;
import defpackage.qf;
import defpackage.ve;
import defpackage.x00;
import java.util.List;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class d extends x00 {
    public final f10 l;
    public c m;
    public VectorDrawableCompat n;

    public d(Context context, ve veVar, f10 f10Var, c cVar) {
        super(context, veVar);
        this.l = f10Var;
        this.m = cVar;
        cVar.drawable = this;
    }

    @Override // defpackage.x00
    public final boolean d(boolean z, boolean z2, boolean z3) {
        VectorDrawableCompat vectorDrawableCompat;
        boolean zD = super.d(z, z2, z3);
        AnimatorDurationScaleProvider animatorDurationScaleProvider = this.c;
        if (animatorDurationScaleProvider != null && animatorDurationScaleProvider.getSystemAnimatorDurationScale(this.a.getContentResolver()) == qf.HUE_RED && (vectorDrawableCompat = this.n) != null) {
            return vectorDrawableCompat.setVisible(z, z2);
        }
        if (!isRunning()) {
            this.m.a();
        }
        if (z && z3) {
            this.m.f();
        }
        return zD;
    }

    @Override // android.graphics.drawable.Drawable
    public final void draw(Canvas canvas) {
        int i;
        VectorDrawableCompat vectorDrawableCompat;
        Rect rect = new Rect();
        if (!getBounds().isEmpty() && isVisible() && canvas.getClipBounds(rect)) {
            AnimatorDurationScaleProvider animatorDurationScaleProvider = this.c;
            ve veVar = this.b;
            if (animatorDurationScaleProvider != null && animatorDurationScaleProvider.getSystemAnimatorDurationScale(this.a.getContentResolver()) == qf.HUE_RED && (vectorDrawableCompat = this.n) != null) {
                vectorDrawableCompat.setBounds(getBounds());
                DrawableCompat.setTint(this.n, veVar.indicatorColors[0]);
                this.n.draw(canvas);
                return;
            }
            canvas.save();
            Rect bounds = getBounds();
            float fB = b();
            ObjectAnimator objectAnimator = this.d;
            boolean z = objectAnimator != null && objectAnimator.isRunning();
            ObjectAnimator objectAnimator2 = this.e;
            boolean z2 = objectAnimator2 != null && objectAnimator2.isRunning();
            f10 f10Var = this.l;
            f10Var.a.a();
            f10Var.a(canvas, bounds, fB, z, z2);
            int i2 = veVar.indicatorTrackGapSize;
            int i3 = this.j;
            Paint paint = this.i;
            if (i2 == 0) {
                this.l.d(canvas, paint, qf.HUE_RED, 1.0f, veVar.trackColor, i3, 0);
                i = i2;
            } else {
                e10 e10Var = this.m.activeIndicators.get(0);
                List<e10> list = this.m.activeIndicators;
                e10 e10Var2 = list.get(list.size() - 1);
                f10 f10Var2 = this.l;
                if (f10Var2 instanceof bs0) {
                    i = i2;
                    f10Var2.d(canvas, paint, qf.HUE_RED, e10Var.a, veVar.trackColor, i3, i);
                    this.l.d(canvas, paint, e10Var2.b, 1.0f, veVar.trackColor, i3, i);
                } else {
                    i = i2;
                    i3 = 0;
                    f10Var2.d(canvas, paint, e10Var2.b, 1.0f + e10Var.a, veVar.trackColor, 0, i);
                }
            }
            for (int i4 = 0; i4 < this.m.activeIndicators.size(); i4++) {
                e10 e10Var3 = this.m.activeIndicators.get(i4);
                this.l.c(canvas, paint, e10Var3, this.j);
                if (i4 > 0 && i > 0) {
                    this.l.d(canvas, paint, this.m.activeIndicators.get(i4 - 1).b, e10Var3.a, veVar.trackColor, i3, i);
                }
            }
            canvas.restore();
        }
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicHeight() {
        return this.l.e();
    }

    @Override // android.graphics.drawable.Drawable
    public final int getIntrinsicWidth() {
        return this.l.f();
    }
}
