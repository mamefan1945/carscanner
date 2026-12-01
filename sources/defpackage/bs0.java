package defpackage;

import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Path;
import android.graphics.PointF;
import android.graphics.Rect;
import android.graphics.RectF;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class bs0 extends f10 {
    public float b;
    public float c;
    public float d;
    public boolean e;
    public float f;

    @Override // defpackage.f10
    public final void a(Canvas canvas, Rect rect, float f, boolean z, boolean z2) {
        this.b = rect.width();
        gs0 gs0Var = (gs0) this.a;
        float f2 = gs0Var.trackThickness;
        canvas.translate((rect.width() / 2.0f) + rect.left, Math.max(qf.HUE_RED, (rect.height() - f2) / 2.0f) + (rect.height() / 2.0f) + rect.top);
        if (gs0Var.a) {
            canvas.scale(-1.0f, 1.0f);
        }
        float f3 = this.b / 2.0f;
        float f4 = f2 / 2.0f;
        canvas.clipRect(-f3, -f4, f3, f4);
        int i = gs0Var.trackThickness;
        int i2 = i / 2;
        int i3 = gs0Var.trackCornerRadius;
        this.e = i2 == i3;
        this.c = i * f;
        this.d = Math.min(i / 2, i3) * f;
        if (z || z2) {
            if ((z && gs0Var.showAnimationBehavior == 2) || (z2 && gs0Var.hideAnimationBehavior == 1)) {
                canvas.scale(1.0f, -1.0f);
            }
            if (z || (z2 && gs0Var.hideAnimationBehavior != 3)) {
                canvas.translate(qf.HUE_RED, ((1.0f - f) * gs0Var.trackThickness) / 2.0f);
            }
        }
        if (z2 && gs0Var.hideAnimationBehavior == 3) {
            this.f = f;
        } else {
            this.f = 1.0f;
        }
    }

    @Override // defpackage.f10
    public final void b(Canvas canvas, Paint paint, int i, int i2) {
        int iA = ix0.a(i, i2);
        gs0 gs0Var = (gs0) this.a;
        if (gs0Var.trackStopIndicatorSize <= 0 || iA == 0) {
            return;
        }
        paint.setStyle(Paint.Style.FILL);
        paint.setColor(iA);
        PointF pointF = new PointF((this.b / 2.0f) - (this.c / 2.0f), qf.HUE_RED);
        int i3 = gs0Var.trackStopIndicatorSize;
        h(canvas, paint, pointF, null, i3, i3);
    }

    @Override // defpackage.f10
    public final void c(Canvas canvas, Paint paint, e10 e10Var, int i) {
        int iA = ix0.a(e10Var.c, i);
        float f = e10Var.a;
        float f2 = e10Var.b;
        int i2 = e10Var.d;
        g(canvas, paint, f, f2, iA, i2, i2);
    }

    @Override // defpackage.f10
    public final void d(Canvas canvas, Paint paint, float f, float f2, int i, int i2, int i3) {
        g(canvas, paint, f, f2, ix0.a(i, i2), i3, i3);
    }

    public final void g(Canvas canvas, Paint paint, float f, float f2, int i, int i2, int i3) {
        float f3;
        float fH = y23.h(f, qf.HUE_RED, 1.0f);
        float fH2 = y23.h(f2, qf.HUE_RED, 1.0f);
        float fC = tx0.c(1.0f - this.f, 1.0f, fH);
        float fC2 = tx0.c(1.0f - this.f, 1.0f, fH2);
        int iH = (int) ((y23.h(fC, qf.HUE_RED, 0.01f) * i2) / 0.01f);
        float fH3 = 1.0f - y23.h(fC2, 0.99f, 1.0f);
        float f4 = this.b;
        int i4 = (int) ((fC * f4) + iH);
        int i5 = (int) ((fC2 * f4) - ((int) ((fH3 * i3) / 0.01f)));
        float f5 = (-f4) / 2.0f;
        if (i4 <= i5) {
            float f6 = this.d;
            float f7 = i4 + f6;
            float f8 = i5 - f6;
            float f9 = f6 * 2.0f;
            paint.setColor(i);
            paint.setAntiAlias(true);
            paint.setStrokeWidth(this.c);
            if (f7 >= f8) {
                h(canvas, paint, new PointF(f7 + f5, qf.HUE_RED), new PointF(f8 + f5, qf.HUE_RED), f9, this.c);
                return;
            }
            paint.setStyle(Paint.Style.STROKE);
            paint.setStrokeCap(this.e ? Paint.Cap.ROUND : Paint.Cap.BUTT);
            float f10 = f7 + f5;
            float f11 = f8 + f5;
            canvas.drawLine(f10, qf.HUE_RED, f11, qf.HUE_RED, paint);
            if (this.e || this.d <= qf.HUE_RED) {
                return;
            }
            paint.setStyle(Paint.Style.FILL);
            if (f7 > qf.HUE_RED) {
                f3 = f9;
                h(canvas, paint, new PointF(f10, qf.HUE_RED), null, f3, this.c);
            } else {
                f3 = f9;
            }
            if (f8 < this.b) {
                h(canvas, paint, new PointF(f11, qf.HUE_RED), null, f3, this.c);
            }
        }
    }

    public final void h(Canvas canvas, Paint paint, PointF pointF, PointF pointF2, float f, float f2) {
        float fMin = Math.min(f2, this.c);
        float f3 = f / 2.0f;
        float fMin2 = Math.min(f3, (this.d * fMin) / this.c);
        RectF rectF = new RectF((-f) / 2.0f, (-fMin) / 2.0f, f3, fMin / 2.0f);
        paint.setStyle(Paint.Style.FILL);
        canvas.save();
        if (pointF2 != null) {
            canvas.translate(pointF2.x, pointF2.y);
            Path path = new Path();
            path.addRoundRect(rectF, fMin2, fMin2, Path.Direction.CCW);
            canvas.clipPath(path);
            canvas.translate(-pointF2.x, -pointF2.y);
        }
        canvas.translate(pointF.x, pointF.y);
        canvas.drawRoundRect(rectF, fMin2, fMin2, paint);
        canvas.restore();
    }
}
