package defpackage;

import android.graphics.Canvas;
import android.graphics.Matrix;
import android.graphics.Path;
import android.graphics.RectF;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class st1 extends zt1 {
    public final wt1 c;
    public final wt1 d;
    public final float e;
    public final float f;

    public st1(wt1 wt1Var, wt1 wt1Var2, float f, float f2) {
        this.c = wt1Var;
        this.d = wt1Var2;
        this.e = f;
        this.f = f2;
    }

    @Override // defpackage.zt1
    public final void a(Matrix matrix, mt1 mt1Var, int i, Canvas canvas) {
        float f;
        float f2;
        float f3;
        float fB = ((b() - c()) + 360.0f) % 360.0f;
        if (fB > 180.0f) {
            fB -= 360.0f;
        }
        if (fB > qf.HUE_RED) {
            return;
        }
        wt1 wt1Var = this.c;
        float f4 = wt1Var.a;
        float f5 = this.e;
        double d = f4 - f5;
        float f6 = wt1Var.b;
        float f7 = this.f;
        double dHypot = Math.hypot(d, f6 - f7);
        wt1 wt1Var2 = this.d;
        double dHypot2 = Math.hypot(wt1Var2.a - wt1Var.a, wt1Var2.b - wt1Var.b);
        float fMin = (float) Math.min(i, Math.min(dHypot, dHypot2));
        double d2 = fMin;
        float f8 = -fB;
        float f9 = fB;
        double dTan = Math.tan(Math.toRadians(f8 / 2.0f)) * d2;
        Matrix matrix2 = this.a;
        if (dHypot > dTan) {
            f = qf.HUE_RED;
            RectF rectF = new RectF(qf.HUE_RED, qf.HUE_RED, (float) (dHypot - dTan), qf.HUE_RED);
            matrix2.set(matrix);
            matrix2.preTranslate(f5, f7);
            matrix2.preRotate(c());
            mt1Var.b(canvas, matrix2, rectF, i);
        } else {
            f = qf.HUE_RED;
        }
        float f10 = fMin * 2.0f;
        RectF rectF2 = new RectF(f, f, f10, f10);
        matrix2.set(matrix);
        matrix2.preTranslate(wt1Var.a, wt1Var.b);
        matrix2.preRotate(c());
        matrix2.preTranslate((float) ((-dTan) - d2), (-2.0f) * fMin);
        int i2 = (int) fMin;
        float[] fArr = {(float) (d2 + dTan), f10};
        mt1Var.getClass();
        if (fB > qf.HUE_RED) {
            f2 = f8;
            f3 = 450.0f + f9;
        } else {
            f2 = f9;
            f3 = 450.0f;
        }
        mt1Var.a(canvas, matrix2, rectF2, i2, f3, f2);
        Path path = mt1Var.g;
        path.rewind();
        path.moveTo(fArr[0], fArr[1]);
        path.arcTo(rectF2, f3, f2);
        path.close();
        canvas.save();
        canvas.concat(matrix2);
        canvas.scale(1.0f, rectF2.height() / rectF2.width());
        canvas.drawPath(path, mt1Var.h);
        canvas.drawPath(path, mt1Var.a);
        canvas.restore();
        if (dHypot2 > dTan) {
            RectF rectF3 = new RectF(qf.HUE_RED, qf.HUE_RED, (float) (dHypot2 - dTan), qf.HUE_RED);
            matrix2.set(matrix);
            matrix2.preTranslate(wt1Var.a, wt1Var.b);
            matrix2.preRotate(b());
            matrix2.preTranslate((float) dTan, qf.HUE_RED);
            mt1Var.b(canvas, matrix2, rectF3, i);
        }
    }

    public final float b() {
        wt1 wt1Var = this.d;
        float f = wt1Var.b;
        wt1 wt1Var2 = this.c;
        return (float) Math.toDegrees(Math.atan((f - wt1Var2.b) / (wt1Var.a - wt1Var2.a)));
    }

    public final float c() {
        wt1 wt1Var = this.c;
        return (float) Math.toDegrees(Math.atan((wt1Var.b - this.f) / (wt1Var.a - this.e)));
    }
}
