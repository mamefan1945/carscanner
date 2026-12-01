package defpackage;

import android.animation.ValueAnimator;
import android.content.Context;
import android.content.res.Resources;
import android.graphics.Canvas;
import android.graphics.ColorFilter;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.Rect;
import android.graphics.RectF;
import android.graphics.drawable.Animatable;
import android.graphics.drawable.Drawable;
import android.view.animation.LinearInterpolator;
import androidx.interpolator.view.animation.FastOutSlowInInterpolator;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ym extends Drawable implements Animatable {
    public static final int DEFAULT = 1;
    public static final int LARGE = 0;
    public static final LinearInterpolator g = new LinearInterpolator();
    public static final FastOutSlowInInterpolator h = new FastOutSlowInInterpolator();
    public static final int[] i = {-16777216};
    public final xm a;
    public float b;
    public final Resources c;
    public final ValueAnimator d;
    public float e;
    public boolean f;

    public ym(Context context) {
        context.getClass();
        this.c = context.getResources();
        xm xmVar = new xm();
        this.a = xmVar;
        xmVar.i = i;
        xmVar.a(0);
        xmVar.h = 2.5f;
        xmVar.b.setStrokeWidth(2.5f);
        invalidateSelf();
        ValueAnimator valueAnimatorOfFloat = ValueAnimator.ofFloat(qf.HUE_RED, 1.0f);
        valueAnimatorOfFloat.addUpdateListener(new vm(this, xmVar));
        valueAnimatorOfFloat.setRepeatCount(-1);
        valueAnimatorOfFloat.setRepeatMode(1);
        valueAnimatorOfFloat.setInterpolator(g);
        valueAnimatorOfFloat.addListener(new wm(this, xmVar));
        this.d = valueAnimatorOfFloat;
    }

    public static void d(float f, xm xmVar) {
        if (f <= 0.75f) {
            xmVar.u = xmVar.i[xmVar.j];
            return;
        }
        float f2 = (f - 0.75f) / 0.25f;
        int[] iArr = xmVar.i;
        int i2 = xmVar.j;
        int i3 = iArr[i2];
        int i4 = iArr[(i2 + 1) % iArr.length];
        int i5 = (i3 >> 24) & p11.ACTION_MASK;
        int i6 = (i3 >> 16) & p11.ACTION_MASK;
        int i7 = (i3 >> 8) & p11.ACTION_MASK;
        int i8 = i3 & p11.ACTION_MASK;
        xmVar.u = ((i5 + ((int) ((((i4 >> 24) & p11.ACTION_MASK) - i5) * f2))) << 24) | ((i6 + ((int) ((((i4 >> 16) & p11.ACTION_MASK) - i6) * f2))) << 16) | ((i7 + ((int) ((((i4 >> 8) & p11.ACTION_MASK) - i7) * f2))) << 8) | (i8 + ((int) (f2 * ((i4 & p11.ACTION_MASK) - i8))));
    }

    public final void a(float f, xm xmVar, boolean z) {
        float interpolation;
        if (this.f) {
            d(f, xmVar);
            float fFloor = (float) (Math.floor(xmVar.m / 0.8f) + 1.0d);
            float f2 = xmVar.k;
            float f3 = xmVar.l;
            xmVar.e = (((f3 - 0.01f) - f2) * f) + f2;
            xmVar.f = f3;
            float f4 = xmVar.m;
            xmVar.g = b2.g(fFloor, f4, f, f4);
            return;
        }
        if (f != 1.0f || z) {
            float f5 = xmVar.m;
            float interpolation2 = xmVar.k;
            FastOutSlowInInterpolator fastOutSlowInInterpolator = h;
            if (f < 0.5f) {
                interpolation = (fastOutSlowInInterpolator.getInterpolation(f / 0.5f) * 0.79f) + 0.01f + interpolation2;
            } else {
                float f6 = interpolation2 + 0.79f;
                interpolation2 = f6 - (((1.0f - fastOutSlowInInterpolator.getInterpolation((f - 0.5f) / 0.5f)) * 0.79f) + 0.01f);
                interpolation = f6;
            }
            float f7 = (0.20999998f * f) + f5;
            float f8 = (f + this.e) * 216.0f;
            xmVar.e = interpolation2;
            xmVar.f = interpolation;
            xmVar.g = f7;
            this.b = f8;
        }
    }

    public final void b(float f, float f2, float f3, float f4) {
        float f5 = this.c.getDisplayMetrics().density;
        float f6 = f2 * f5;
        xm xmVar = this.a;
        xmVar.h = f6;
        xmVar.b.setStrokeWidth(f6);
        xmVar.q = f * f5;
        xmVar.a(0);
        xmVar.r = (int) (f3 * f5);
        xmVar.s = (int) (f4 * f5);
    }

    public final void c(int i2) {
        if (i2 == 0) {
            b(11.0f, 3.0f, 12.0f, 6.0f);
        } else {
            b(7.5f, 2.5f, 10.0f, 5.0f);
        }
        invalidateSelf();
    }

    @Override // android.graphics.drawable.Drawable
    public final void draw(Canvas canvas) {
        Rect bounds = getBounds();
        canvas.save();
        canvas.rotate(this.b, bounds.exactCenterX(), bounds.exactCenterY());
        xm xmVar = this.a;
        Paint paint = xmVar.b;
        RectF rectF = xmVar.a;
        float f = xmVar.q;
        float fMin = (xmVar.h / 2.0f) + f;
        if (f <= qf.HUE_RED) {
            fMin = (Math.min(bounds.width(), bounds.height()) / 2.0f) - Math.max((xmVar.r * xmVar.p) / 2.0f, xmVar.h / 2.0f);
        }
        rectF.set(bounds.centerX() - fMin, bounds.centerY() - fMin, bounds.centerX() + fMin, bounds.centerY() + fMin);
        float f2 = xmVar.e;
        float f3 = xmVar.g;
        float f4 = (f2 + f3) * 360.0f;
        float f5 = ((xmVar.f + f3) * 360.0f) - f4;
        paint.setColor(xmVar.u);
        paint.setAlpha(xmVar.t);
        float f6 = xmVar.h / 2.0f;
        rectF.inset(f6, f6);
        canvas.drawCircle(rectF.centerX(), rectF.centerY(), rectF.width() / 2.0f, xmVar.d);
        float f7 = -f6;
        rectF.inset(f7, f7);
        canvas.drawArc(rectF, f4, f5, false, paint);
        Paint paint2 = xmVar.c;
        if (xmVar.n) {
            Path path = xmVar.o;
            if (path == null) {
                Path path2 = new Path();
                xmVar.o = path2;
                path2.setFillType(Path.FillType.EVEN_ODD);
            } else {
                path.reset();
            }
            float fMin2 = Math.min(rectF.width(), rectF.height()) / 2.0f;
            float f8 = (xmVar.r * xmVar.p) / 2.0f;
            xmVar.o.moveTo(qf.HUE_RED, qf.HUE_RED);
            xmVar.o.lineTo(xmVar.r * xmVar.p, qf.HUE_RED);
            Path path3 = xmVar.o;
            float f9 = xmVar.r;
            float f10 = xmVar.p;
            path3.lineTo((f9 * f10) / 2.0f, xmVar.s * f10);
            xmVar.o.offset((rectF.centerX() + fMin2) - f8, (xmVar.h / 2.0f) + rectF.centerY());
            xmVar.o.close();
            paint2.setColor(xmVar.u);
            paint2.setAlpha(xmVar.t);
            canvas.save();
            canvas.rotate(f4 + f5, rectF.centerX(), rectF.centerY());
            canvas.drawPath(xmVar.o, paint2);
            canvas.restore();
        }
        canvas.restore();
    }

    @Override // android.graphics.drawable.Drawable
    public final int getAlpha() {
        return this.a.t;
    }

    @Override // android.graphics.drawable.Drawable
    public final int getOpacity() {
        return -3;
    }

    @Override // android.graphics.drawable.Animatable
    public final boolean isRunning() {
        return this.d.isRunning();
    }

    @Override // android.graphics.drawable.Drawable
    public final void setAlpha(int i2) {
        this.a.t = i2;
        invalidateSelf();
    }

    @Override // android.graphics.drawable.Drawable
    public final void setColorFilter(ColorFilter colorFilter) {
        this.a.b.setColorFilter(colorFilter);
        invalidateSelf();
    }

    @Override // android.graphics.drawable.Animatable
    public final void start() {
        ValueAnimator valueAnimator = this.d;
        valueAnimator.cancel();
        xm xmVar = this.a;
        float f = xmVar.e;
        xmVar.k = f;
        float f2 = xmVar.f;
        xmVar.l = f2;
        xmVar.m = xmVar.g;
        if (f2 != f) {
            this.f = true;
            valueAnimator.setDuration(666L);
            valueAnimator.start();
            return;
        }
        xmVar.a(0);
        xmVar.k = qf.HUE_RED;
        xmVar.l = qf.HUE_RED;
        xmVar.m = qf.HUE_RED;
        xmVar.e = qf.HUE_RED;
        xmVar.f = qf.HUE_RED;
        xmVar.g = qf.HUE_RED;
        valueAnimator.setDuration(1332L);
        valueAnimator.start();
    }

    @Override // android.graphics.drawable.Animatable
    public final void stop() {
        this.d.cancel();
        this.b = qf.HUE_RED;
        xm xmVar = this.a;
        if (xmVar.n) {
            xmVar.n = false;
        }
        xmVar.a(0);
        xmVar.k = qf.HUE_RED;
        xmVar.l = qf.HUE_RED;
        xmVar.m = qf.HUE_RED;
        xmVar.e = qf.HUE_RED;
        xmVar.f = qf.HUE_RED;
        xmVar.g = qf.HUE_RED;
        invalidateSelf();
    }
}
