package defpackage;

import com.google.android.material.shape.EdgeTreatment;
import com.google.android.material.shape.ShapePath;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class q81 extends EdgeTreatment {
    public final xv0 a;
    public final float b;

    public q81(xv0 xv0Var, float f) {
        this.a = xv0Var;
        this.b = f;
    }

    @Override // com.google.android.material.shape.EdgeTreatment
    public final boolean a() {
        this.a.getClass();
        return true;
    }

    @Override // com.google.android.material.shape.EdgeTreatment
    public final void getEdgePath(float f, float f2, float f3, ShapePath shapePath) {
        this.a.getEdgePath(f, f2 - this.b, f3, shapePath);
    }
}
