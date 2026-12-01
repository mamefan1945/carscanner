package defpackage;

import com.google.android.material.shape.CornerTreatment;
import com.google.android.material.shape.ShapePath;

/* JADX INFO: compiled from: r8-map-id-605460050435b9170cc599cb551ca9babcb8ad40528542e9f0b0df416fd92d4b */
/* JADX INFO: loaded from: classes.dex */
public final class ym1 extends CornerTreatment {
    public final float a = -1.0f;

    @Override // com.google.android.material.shape.CornerTreatment
    public final void getCornerPath(ShapePath shapePath, float f, float f2, float f3) {
        shapePath.reset(qf.HUE_RED, f3 * f2, 180.0f, 180.0f - f);
        float f4 = f3 * 2.0f * f2;
        shapePath.addArc(qf.HUE_RED, qf.HUE_RED, f4, f4, 180.0f, f);
    }
}
