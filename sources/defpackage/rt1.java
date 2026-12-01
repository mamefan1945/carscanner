package defpackage;

import android.graphics.Canvas;
import android.graphics.Matrix;
import android.graphics.RectF;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class rt1 extends zt1 {
    public final ut1 c;

    public rt1(ut1 ut1Var) {
        this.c = ut1Var;
    }

    @Override // defpackage.zt1
    public final void a(Matrix matrix, mt1 mt1Var, int i, Canvas canvas) {
        RectF rectF = ut1.a;
        ut1 ut1Var = this.c;
        mt1Var.a(canvas, matrix, new RectF(ut1Var.left, ut1Var.top, ut1Var.right, ut1Var.bottom), i, ut1Var.startAngle, ut1Var.sweepAngle);
    }
}
