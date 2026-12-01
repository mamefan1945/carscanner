package defpackage;

import android.animation.ObjectAnimator;
import android.content.Context;
import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Rect;
import androidx.dynamicanimation.animation.SpringAnimation;
import androidx.dynamicanimation.animation.SpringForce;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ly extends x00 {
    public static final ky q = new ky("indicatorLevel");
    public final f10 l;
    public final SpringForce m;
    public final SpringAnimation n;
    public final e10 o;
    public boolean p;

    public ly(Context context, ve veVar, f10 f10Var) {
        super(context, veVar);
        this.p = false;
        this.l = f10Var;
        this.o = new e10();
        SpringForce springForce = new SpringForce();
        this.m = springForce;
        springForce.setDampingRatio(1.0f);
        springForce.setStiffness(50.0f);
        SpringAnimation springAnimation = new SpringAnimation(this, q);
        this.n = springAnimation;
        springAnimation.setSpring(springForce);
        if (this.h != 1.0f) {
            this.h = 1.0f;
            invalidateSelf();
        }
    }

    @Override // defpackage.x00
    public final boolean d(boolean z, boolean z2, boolean z3) {
        boolean zD = super.d(z, z2, z3);
        float systemAnimatorDurationScale = this.c.getSystemAnimatorDurationScale(this.a.getContentResolver());
        if (systemAnimatorDurationScale == qf.HUE_RED) {
            this.p = true;
            return zD;
        }
        this.p = false;
        this.m.setStiffness(50.0f / systemAnimatorDurationScale);
        return zD;
    }

    @Override // android.graphics.drawable.Drawable
    public final void draw(Canvas canvas) {
        Rect rect = new Rect();
        if (!getBounds().isEmpty() && isVisible() && canvas.getClipBounds(rect)) {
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
            Paint.Style style = Paint.Style.FILL;
            Paint paint = this.i;
            paint.setStyle(style);
            paint.setAntiAlias(true);
            ve veVar = this.b;
            int i = veVar.indicatorColors[0];
            e10 e10Var = this.o;
            e10Var.c = i;
            int iH = veVar.indicatorTrackGapSize;
            f10 f10Var2 = this.l;
            if (iH > 0) {
                if (!(f10Var2 instanceof bs0)) {
                    iH = (int) ((y23.h(e10Var.b, qf.HUE_RED, 0.01f) * iH) / 0.01f);
                }
                this.l.d(canvas, paint, e10Var.b, 1.0f, veVar.trackColor, this.j, iH);
            } else {
                f10Var2.d(canvas, paint, qf.HUE_RED, 1.0f, veVar.trackColor, this.j, 0);
            }
            int i2 = this.j;
            f10 f10Var3 = this.l;
            f10Var3.c(canvas, paint, e10Var, i2);
            f10Var3.b(canvas, paint, veVar.indicatorColors[0], this.j);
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

    @Override // android.graphics.drawable.Drawable
    public final void jumpToCurrentState() {
        this.n.skipToEnd();
        this.o.b = getLevel() / 10000.0f;
        invalidateSelf();
    }

    @Override // android.graphics.drawable.Drawable
    public final boolean onLevelChange(int i) {
        boolean z = this.p;
        e10 e10Var = this.o;
        SpringAnimation springAnimation = this.n;
        if (!z) {
            springAnimation.setStartValue(e10Var.b * 10000.0f);
            springAnimation.animateToFinalPosition(i);
            return true;
        }
        springAnimation.skipToEnd();
        e10Var.b = i / 10000.0f;
        invalidateSelf();
        return true;
    }
}
