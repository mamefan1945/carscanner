package defpackage;

import android.graphics.Canvas;
import android.graphics.Matrix;
import android.graphics.RectF;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class tt1 extends zt1 {
    public final wt1 c;
    public final float d;
    public final float e;

    public tt1(wt1 wt1Var, float f, float f2) {
        this.c = wt1Var;
        this.d = f;
        this.e = f2;
    }

    @Override // defpackage.zt1
    public final void a(Matrix matrix, mt1 mt1Var, int i, Canvas canvas) {
        wt1 wt1Var = this.c;
        float f = wt1Var.b;
        float f2 = this.e;
        float f3 = wt1Var.a;
        float f4 = this.d;
        RectF rectF = new RectF(qf.HUE_RED, qf.HUE_RED, (float) Math.hypot(f - f2, f3 - f4), qf.HUE_RED);
        Matrix matrix2 = this.a;
        matrix2.set(matrix);
        matrix2.preTranslate(f4, f2);
        matrix2.preRotate(b());
        mt1Var.b(canvas, matrix2, rectF, i);
    }

    public final float b() {
        wt1 wt1Var = this.c;
        return (float) Math.toDegrees(Math.atan((wt1Var.b - this.e) / (wt1Var.a - this.d)));
    }
}
