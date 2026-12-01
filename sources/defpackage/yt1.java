package defpackage;

import android.graphics.Matrix;
import android.graphics.Path;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class yt1 extends xt1 {

    @Deprecated
    public float controlX;

    @Deprecated
    public float controlY;

    @Deprecated
    public float endX;

    @Deprecated
    public float endY;

    @Override // defpackage.xt1
    public final void a(Matrix matrix, Path path) {
        Matrix matrix2 = this.matrix;
        matrix.invert(matrix2);
        path.transform(matrix2);
        path.quadTo(this.controlX, this.controlY, this.endX, this.endY);
        path.transform(matrix);
    }
}
