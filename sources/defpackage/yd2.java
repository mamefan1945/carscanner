package defpackage;

import android.graphics.Matrix;
import android.view.View;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yd2 extends xd2 {
    @Override // defpackage.nr2
    public final float d(View view) {
        return view.getTransitionAlpha();
    }

    @Override // defpackage.nr2
    public final void l(View view, float f) {
        view.setTransitionAlpha(f);
    }

    @Override // defpackage.xd2
    public final void q(View view, Matrix matrix) {
        view.setAnimationMatrix(matrix);
    }

    @Override // defpackage.xd2
    public final void r(View view, int i, int i2, int i3, int i4) {
        view.setLeftTopRightBottom(i, i2, i3, i4);
    }

    @Override // defpackage.xd2
    public final void s(int i, View view) {
        view.setTransitionVisibility(i);
    }

    @Override // defpackage.xd2
    public final void t(View view, Matrix matrix) {
        view.transformMatrixToGlobal(matrix);
    }

    @Override // defpackage.xd2
    public final void u(View view, Matrix matrix) {
        view.transformMatrixToLocal(matrix);
    }
}
