package defpackage;

import android.graphics.Canvas;
import android.graphics.Paint;
import android.graphics.Rect;
import android.graphics.RectF;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tm extends f10 {
    public float b;
    public float c;
    public float d;
    public boolean e;
    public float f;

    @Override // defpackage.f10
    public final void a(Canvas canvas, Rect rect, float f, boolean z, boolean z2) {
        float fWidth = rect.width() / i();
        float fHeight = rect.height() / i();
        zm zmVar = (zm) this.a;
        float f2 = (zmVar.indicatorSize / 2.0f) + zmVar.indicatorInset;
        canvas.translate((f2 * fWidth) + rect.left, (f2 * fHeight) + rect.top);
        canvas.rotate(-90.0f);
        canvas.scale(fWidth, fHeight);
        if (zmVar.indicatorDirection != 0) {
            canvas.scale(1.0f, -1.0f);
        }
        float f3 = -f2;
        canvas.clipRect(f3, f3, f2, f2);
        int i = zmVar.trackThickness;
        int i2 = i / 2;
        int i3 = zmVar.trackCornerRadius;
        this.e = i2 <= i3;
        this.b = i * f;
        this.c = Math.min(i / 2, i3) * f;
        int i4 = zmVar.indicatorSize;
        int i5 = zmVar.trackThickness;
        float f4 = (i4 - i5) / 2.0f;
        this.d = f4;
        if (z || z2) {
            if ((z && zmVar.showAnimationBehavior == 2) || (z2 && zmVar.hideAnimationBehavior == 1)) {
                this.d = (((1.0f - f) * i5) / 2.0f) + f4;
            } else if ((z && zmVar.showAnimationBehavior == 1) || (z2 && zmVar.hideAnimationBehavior == 2)) {
                this.d = f4 - (((1.0f - f) * i5) / 2.0f);
            }
        }
        if (z2 && zmVar.hideAnimationBehavior == 3) {
            this.f = f;
        } else {
            this.f = 1.0f;
        }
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

    @Override // defpackage.f10
    public final int e() {
        return i();
    }

    @Override // defpackage.f10
    public final int f() {
        return i();
    }

    public final void g(Canvas canvas, Paint paint, float f, float f2, int i, int i2, int i3) {
        float f3 = f2 >= f ? f2 - f : (f2 + 1.0f) - f;
        float f4 = f % 1.0f;
        if (this.f < 1.0f) {
            float f5 = f4 + f3;
            if (f5 > 1.0f) {
                g(canvas, paint, f4, 1.0f, i, i2, 0);
                g(canvas, paint, 1.0f, f5, i, 0, i3);
                return;
            }
        }
        float degrees = (float) Math.toDegrees(this.c / this.d);
        if (f4 == qf.HUE_RED && f3 >= 0.99f) {
            f3 += (((degrees * 2.0f) / 360.0f) * (f3 - 0.99f)) / 0.01f;
        }
        float fC = tx0.c(1.0f - this.f, 1.0f, f4);
        float fC2 = tx0.c(qf.HUE_RED, this.f, f3);
        float degrees2 = (float) Math.toDegrees(i2 / this.d);
        float degrees3 = ((fC2 * 360.0f) - degrees2) - ((float) Math.toDegrees(i3 / this.d));
        float f6 = (fC * 360.0f) + degrees2;
        if (degrees3 <= qf.HUE_RED) {
            return;
        }
        paint.setAntiAlias(true);
        paint.setColor(i);
        paint.setStrokeWidth(this.b);
        float f7 = degrees * 2.0f;
        if (degrees3 < f7) {
            float f8 = degrees3 / f7;
            paint.setStyle(Paint.Style.FILL);
            h(canvas, paint, (degrees * f8) + f6, this.c * 2.0f, this.b, f8);
            return;
        }
        float f9 = this.d;
        float f10 = -f9;
        RectF rectF = new RectF(f10, f10, f9, f9);
        paint.setStyle(Paint.Style.STROKE);
        paint.setStrokeCap(this.e ? Paint.Cap.ROUND : Paint.Cap.BUTT);
        float f11 = f6 + degrees;
        canvas.drawArc(rectF, f11, degrees3 - f7, false, paint);
        if (this.e || this.c <= qf.HUE_RED) {
            return;
        }
        paint.setStyle(Paint.Style.FILL);
        h(canvas, paint, f11, this.c * 2.0f, this.b, 1.0f);
        h(canvas, paint, (f6 + degrees3) - degrees, this.c * 2.0f, this.b, 1.0f);
    }

    public final void h(Canvas canvas, Paint paint, float f, float f2, float f3, float f4) {
        float fMin = (int) Math.min(f3, this.b);
        float f5 = f2 / 2.0f;
        float fMin2 = Math.min(f5, (this.c * fMin) / this.b);
        RectF rectF = new RectF((-fMin) / 2.0f, (-f2) / 2.0f, fMin / 2.0f, f5);
        canvas.save();
        double d = f;
        canvas.translate((float) (Math.cos(Math.toRadians(d)) * ((double) this.d)), (float) (Math.sin(Math.toRadians(d)) * ((double) this.d)));
        canvas.rotate(f);
        canvas.scale(f4, f4);
        canvas.drawRoundRect(rectF, fMin2, fMin2, paint);
        canvas.restore();
    }

    public final int i() {
        ve veVar = this.a;
        return (((zm) veVar).indicatorInset * 2) + ((zm) veVar).indicatorSize;
    }
}
