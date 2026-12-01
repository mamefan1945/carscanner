package defpackage;

import com.google.android.material.shape.EdgeTreatment;
import com.google.android.material.shape.ShapePath;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class xv0 extends EdgeTreatment {
    public final float a;

    public xv0(float f) {
        this.a = f - 0.001f;
    }

    @Override // com.google.android.material.shape.EdgeTreatment
    public final void getEdgePath(float f, float f2, float f3, ShapePath shapePath) {
        float f4 = this.a;
        float fSqrt = (float) ((Math.sqrt(2.0d) * ((double) f4)) / 2.0d);
        float fSqrt2 = (float) Math.sqrt(Math.pow(f4, 2.0d) - Math.pow(fSqrt, 2.0d));
        shapePath.reset(f2 - fSqrt, ((float) (-((Math.sqrt(2.0d) * ((double) f4)) - ((double) f4)))) + fSqrt2);
        shapePath.lineTo(f2, (float) (-((Math.sqrt(2.0d) * ((double) f4)) - ((double) f4))));
        shapePath.lineTo(f2 + fSqrt, ((float) (-((Math.sqrt(2.0d) * ((double) f4)) - ((double) f4)))) + fSqrt2);
    }
}
