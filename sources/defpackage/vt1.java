package defpackage;

import android.graphics.Matrix;
import android.graphics.Path;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class vt1 extends xt1 {
    public float a;
    public float b;
    public float c;
    public float d;
    public float e;
    public float f;

    @Override // defpackage.xt1
    public final void a(Matrix matrix, Path path) {
        Matrix matrix2 = this.matrix;
        matrix.invert(matrix2);
        path.transform(matrix2);
        path.cubicTo(this.a, this.b, this.c, this.d, this.e, this.f);
        path.transform(matrix);
    }
}
